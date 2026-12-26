# Produces a signed installer from the unsigned installer built by GitHub Actions.
#
# The files are extracted from the given MSI (or the zip of the GitHub artifact containing it), signed, and put back in a
# copy of the MSI. The resulting MSI is signed too, and its contents are verified. Nothing is built locally.
# LibMagic (Pimax) and openvr_api.dll (Valve) are already signed and left untouched.
#
# For testing, a build output folder such as bin\x64\Release can be given instead: its files are signed in place.
#
# Usage: .\Sign-Release.ps1 <path to PimaxMagic4All-unsigned.msi, Setup.zip or a build output folder>

param(
    [Parameter(Mandatory = $true)]
    [string]$Installer
)

$ErrorActionPreference = 'Stop'

$description = 'PimaxMagic4All'
$url = 'https://github.com/mbucchia/PimaxMagic4All'

# The files to sign, by file name inside the MSI.
$filesToSign = @(
    'DFR-UI.exe'
    'libPVRClient64.dll'
    'libPVRClient32.dll'
    'VarjoLib.dll'
    'VarjoLib32.dll'
)

# Locate signtool.exe: PATH first, then the newest Windows SDK.
$signtool = (Get-Command signtool.exe -ErrorAction SilentlyContinue).Source
if (-not $signtool) {
    $signtool = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\signtool.exe" -ErrorAction SilentlyContinue |
        Sort-Object { [version]$_.Directory.Parent.Name } -ErrorAction SilentlyContinue |
        Select-Object -Last 1 -ExpandProperty FullName
}
if (-not $signtool) {
    throw 'Could not find signtool.exe'
}

# Signs all the files with a single signtool command, to enter the PIN only once.
function Invoke-Sign([string[]]$paths) {
    & $signtool sign /fd sha256 /n "Matthieu Bucchianeri" /d $description /du $url /tr http://timestamp.digicert.com /td sha256 /a @paths
    if ($LASTEXITCODE -ne 0) {
        throw "signtool failed for $($paths -join ', ') (exit code $LASTEXITCODE)"
    }
}

function Test-Signature([string]$path) {
    & $signtool verify /pa /q $path
    if ($LASTEXITCODE -ne 0) {
        throw "Signature verification failed for $path (exit code $LASTEXITCODE)"
    }
}

# Helpers for the Windows Installer automation interface, which PowerShell cannot call directly.
function Invoke-Member($object, [string]$name, [string]$kind, [object[]]$arguments) {
    # The values must not be wrapped into PowerShell objects.
    for ($i = 0; $i -lt $arguments.Count; $i++) {
        $arguments[$i] = $arguments[$i].PSObject.BaseObject
    }
    $object.GetType().InvokeMember($name, $kind, $null, $object, $arguments)
}
function Invoke-Method($object, [string]$name, [object[]]$arguments) {
    Invoke-Member $object $name 'InvokeMethod' $arguments
}
function Get-Property($object, [string]$name, [object[]]$arguments) {
    Invoke-Member $object $name 'GetProperty' $arguments
}
function Set-Property($object, [string]$name, [object[]]$arguments) {
    [void](Invoke-Member $object $name 'SetProperty' $arguments)
}

# The MSI stays locked until all the objects are released.
function Remove-ComObject($object) {
    [void][System.Runtime.InteropServices.Marshal]::FinalReleaseComObject($object.PSObject.BaseObject)
}

# Runs a SQL query and returns the rows, as arrays of strings.
function Invoke-MsiQuery($database, [string]$sql) {
    $view = Invoke-Method $database 'OpenView' @($sql)
    [void](Invoke-Method $view 'Execute')
    if ($sql -like 'SELECT*') {
        while ($record = Invoke-Method $view 'Fetch') {
            $row = @()
            for ($i = 1; $i -le (Get-Property $record 'FieldCount'); $i++) {
                $row += Get-Property $record 'StringData' @($i)
            }
            , $row
            Remove-ComObject $record
        }
    }
    [void](Invoke-Method $view 'Close')
    Remove-ComObject $view
}

# Opens an MSI, passes it to the script block, then closes it. Changes are saved if there was no error.
function Use-Msi([string]$msi, [int]$mode, [scriptblock]$script) {
    $windowsInstaller = New-Object -ComObject WindowsInstaller.Installer
    $database = Invoke-Method $windowsInstaller 'OpenDatabase' @($msi, $mode)
    try {
        & $script $database
        if ($mode -ne 0) {
            [void](Invoke-Method $database 'Commit')
        }
    } finally {
        Remove-ComObject $database
        Remove-ComObject $windowsInstaller
    }
}

# Extracts the files of an MSI (administrative install) and returns the path of each file, by file name.
function Expand-Msi([string]$msi, [string]$destination, [string[]]$names) {
    $process = Start-Process msiexec.exe -ArgumentList @('/a', "`"$msi`"", '/qn', "TARGETDIR=`"$destination`"") -Wait -PassThru
    if ($process.ExitCode -ne 0) {
        throw "Could not extract $msi (msiexec exit code $($process.ExitCode))"
    }
    $paths = @{}
    foreach ($name in $names) {
        $found = @(Get-ChildItem $destination -Recurse -File | Where-Object { $_.Name -eq $name })
        if ($found.Count -ne 1) {
            throw "Expected exactly one $name in $msi, found $($found.Count)"
        }
        $paths[$name] = $found[0].FullName
    }
    $paths
}

# Creates a cabinet with the files in the given order, stored under their key in the File table.
function New-Cabinet([string]$cabinet, $files, $paths) {
    $directives = "$cabinet.ddf"
    @(
        ".Set DiskDirectoryTemplate=`"$(Split-Path $cabinet)`""
        ".Set CabinetNameTemplate=`"$(Split-Path $cabinet -Leaf)`""
        ".Set InfFileName=`"$cabinet.inf`""
        ".Set RptFileName=`"$cabinet.rpt`""
        '.Set MaxDiskSize=0'
        '.Set UniqueFiles=OFF'
        '.Set Cabinet=ON'
        '.Set Compress=ON'
        '.Set CompressionType=LZX'
        $files | ForEach-Object { "`"$($paths[$_.Name])`" $($_.Key)" }
    ) | Set-Content $directives -Encoding Default
    $output = & makecab.exe /V1 /F $directives
    if ($LASTEXITCODE -ne 0) {
        $output | Out-Host
        throw "makecab failed (exit code $LASTEXITCODE)"
    }
}

if (Test-Path $Installer -PathType Container) {
    $paths = $filesToSign | ForEach-Object { Join-Path $Installer $_ }
    foreach ($path in $paths) {
        if (-not (Test-Path $path)) {
            throw "Could not find $path"
        }
    }
    Write-Host "Signing $($filesToSign -join ', ')"
    Invoke-Sign $paths
    foreach ($path in $paths) {
        Test-Signature $path
    }
    Write-Host 'Done'
    return
}

$work = Join-Path ([System.IO.Path]::GetTempPath()) "PimaxMagic4All-Sign-$([guid]::NewGuid())"
New-Item -ItemType Directory $work | Out-Null
try {
    # Accept the zip of the GitHub artifact as well as the MSI itself.
    $Installer = (Resolve-Path $Installer).Path
    $outputFolder = Split-Path $Installer
    if ([System.IO.Path]::GetExtension($Installer) -eq '.zip') {
        Expand-Archive $Installer (Join-Path $work 'zip')
        $Installer = (Get-ChildItem (Join-Path $work 'zip') -Recurse -Filter '*.msi' | Select-Object -First 1).FullName
        if (-not $Installer) {
            throw 'No MSI found in the zip'
        }
    }
    $outputMsi = Join-Path $outputFolder 'PimaxMagic4All.msi'
    if ($outputMsi -eq $Installer) {
        throw "The signed installer would overwrite $Installer, rename it first"
    }

    Write-Host "Extracting $Installer"
    $content = Use-Msi $Installer 0 {
        param($database)
        @{
            Files = @(Invoke-MsiQuery $database 'SELECT `File`, `FileName` FROM `File` ORDER BY `Sequence`' |
                    ForEach-Object { [pscustomobject]@{ Key = $_[0]; Name = ($_[1] -split '\|')[-1] } })
            Cabinets = @(Invoke-MsiQuery $database 'SELECT `Cabinet`, `DiskId` FROM `Media`' | ForEach-Object { $_[0] })
            Hashes = @(Invoke-MsiQuery $database 'SELECT `File_`, `Options` FROM `MsiFileHash`' | ForEach-Object { $_[0] })
        }
    }
    if ($content.Cabinets.Count -ne 1 -or $content.Cabinets[0] -notlike '#*') {
        throw 'Expected the installer to have a single embedded cabinet'
    }
    if ($content.Files | Where-Object { $filesToSign -contains $_.Name -and $content.Hashes -contains $_.Key }) {
        throw 'The installer has hashes for the files to sign, this is not supported'
    }
    $names = $content.Files.Name
    $extracted = Expand-Msi $Installer (Join-Path $work 'unsigned') $names

    Write-Host "Signing $($filesToSign -join ', ')"
    Invoke-Sign ($filesToSign | ForEach-Object { $extracted[$_] })
    foreach ($name in $filesToSign) {
        Test-Signature $extracted[$name]
    }

    Write-Host 'Updating the installer'
    $cabinet = Join-Path $work 'files.cab'
    New-Cabinet $cabinet $content.Files $extracted
    $signedMsi = Join-Path $work 'PimaxMagic4All.msi'
    Copy-Item $Installer $signedMsi
    Set-ItemProperty $signedMsi IsReadOnly $false
    Use-Msi $signedMsi 1 {
        param($database)

        foreach ($file in $content.Files) {
            $size = (Get-Item $extracted[$file.Name]).Length
            Invoke-MsiQuery $database "UPDATE ``File`` SET ``FileSize`` = $size WHERE ``File`` = '$($file.Key)'"
        }

        # Replace the embedded cabinet.
        $stream = $content.Cabinets[0].Substring(1)
        $view = Invoke-Method $database 'OpenView' @("SELECT ``Name``, ``Data`` FROM ``_Streams`` WHERE ``Name`` = '$stream'")
        [void](Invoke-Method $view 'Execute')
        $record = Invoke-Method $view 'Fetch'
        if (-not $record) {
            throw "Could not find the cabinet $stream"
        }
        [void](Invoke-Method $record 'SetStream' @(2, $cabinet))
        [void](Invoke-Method $view 'Modify' @(3, $record)) # msiViewModifyAssign
        [void](Invoke-Method $view 'Close')
        Remove-ComObject $record
        Remove-ComObject $view

        # Windows Installer requires each different package to have its own code.
        $summary = Get-Property $database 'SummaryInformation' @(1)
        Set-Property $summary 'Property' @(9, "{$([guid]::NewGuid().ToString().ToUpper())}")
        [void](Invoke-Method $summary 'Persist')
        Remove-ComObject $summary
    }

    Write-Host 'Signing the installer'
    Invoke-Sign $signedMsi
    Test-Signature $signedMsi

    # Make sure that the installer contains all the files, and the signed ones.
    $packaged = Expand-Msi $signedMsi (Join-Path $work 'signed') $names
    foreach ($name in $names) {
        if ((Get-FileHash $packaged[$name]).Hash -ne (Get-FileHash $extracted[$name]).Hash) {
            throw "$name is not the expected file"
        }
    }
    foreach ($name in $filesToSign) {
        Test-Signature $packaged[$name]
        Write-Host "Verified $name"
    }

    Copy-Item $signedMsi $outputMsi -Force
    Write-Host "Done: $outputMsi"
} finally {
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
}
