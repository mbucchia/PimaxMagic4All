# Code-signs the PimaxMagic4All binaries (DFR-UI.exe, our libPVRClient DLLs, and VarjoLib).
# LibMagic (Pimax) and openvr_api.dll (Valve) are already signed and left untouched.

param(
    # Folder containing the files to sign. Defaults to the x64 Release output.
    [string]$Path = (Join-Path $PSScriptRoot 'bin\x64\Release')
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path $Path)) {
    throw "Could not find $Path"
}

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

$files = 'DFR-UI.exe', 'libPVRClient64.dll', 'libPVRClient32.dll', 'VarjoLib.dll', 'VarjoLib32.dll'

foreach ($file in $files) {
    $fullPath = Join-Path $Path $file
    if (-not (Test-Path $fullPath)) {
        throw "$file not found in $Path"
    }
    Write-Host "Signing $file"
    & $signtool sign /fd sha256 /n "Matthieu Bucchianeri" /d "PimaxMagic4All" /tr http://timestamp.digicert.com /td sha256 /a $fullPath
    if ($LASTEXITCODE -ne 0) {
        throw "signtool failed for $file (exit code $LASTEXITCODE)"
    }
}

Write-Host 'Done.'
