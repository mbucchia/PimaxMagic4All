# Pimax Foveated Rendering for All

## What does it do?

This utility lets you use the Pimax Foveated Rendering feature with headsets other than Pimax. It re-implements a few parts of the Pimax PVR API (publicly available [from Pimax's website](https://developer.pimax.com/document/sdk/native/native-pc-xr-sdk.html)) to allow the Pimax Foveated Rendering code to run without the rest of the Pimax software. It loads the Pimax Foveated Rendering library (`LibMagicD3D1164.dll`, available from the Pimax Play software) into the currently running OpenVR (SteamVR) or OpenXR application. Only Direct3D 11 applications are supported.

Pimax is a Virtual Reality headset vendor who most recently released the [Pimax Crystal](https://pimax.com/crystal/), a high-end headset with support for eye tracking and therefore Dynamic Foveated Rendering (DFR) through their software suite.

**!!! IF YOU USE A PIMAX HEADSET YOU DO NOT NEED THIS UTILITY !!!**

# More details and instructions on the [the wiki](https://github.com/mbucchia/PimaxMagic4All/wiki)!

## Installing

**PLEASE READ ALL THE INSTRUCTIONS BELOW CAREFULLY.**

Download `PimaxMagic4All.msi` from the [Releases](https://github.com/mbucchia/PimaxMagic4All/releases/latest) page, then run it. This also enables support for OpenXR games.

Please refer to the wiki for additional steps specific to your headset in order to enable eye tracking (when applicable).

## Running

Open `PimaxMagic4All` from the Start menu.

**This app must be running in order to initiate Foveated Rendering.**

**If you want to run a game WITHOUT Foveated Rendering, you can simply make sure that `PimaxMagic4All` is NOT OPEN when you start your game!**

![image](images/no-app.png)

Support for OpenXR games can be turned off and on with the "Enable/Disable OpenXR support" button, which requires administrator privileges and is shown when no OpenVR game is running. Changes apply to OpenXR games started afterwards.

Start the game of your choice (for OpenVR games, start SteamVR first). Enable Foveated Rendering in the user interface through the setting of your choice (Maximum means best performance but possibly more noticeable degradation in quality).

If all went well, you will now have foveated rendering in your app. In case of doubt, see [Troubleshooting](#troubleshooting) for ways to check whether a game is working properly.

![image](images/fr-on.png)

## Troubleshooting

- Restart the `PimaxMagic4All` utility.

- For OpenVR games, try pressing the "Try Re-Attach" button.

- For OpenXR games, make sure that OpenXR support was enabled before starting the game, and that `PimaxMagic4All` is open.

## Uninstalling

Uninstall `PimaxMagic4All` from the Windows settings, under "Installed apps".

## Updating the LibMagic DLLs

You probably don't need to do this, but just in case Pimax publishes significant fixes/improvements...

1) Install [Pimax Play](https://pimax.com/pimax-pc) from the Pimax website. This is temporary, you can uninstall it after we grab the necessary files.
**The DLLs included in this release are from Pimax Play 2.0.2.**

2) Go to `%ProgramFiles%\Pimax\Runtime` and copy the `LibMagicD3D1164.dll` and `LibMagicD3D1132.dll` files into the folder where you installed the Foveated Rendering Utility (`%ProgramFiles%\PimaxMagic4All` by default). This requires administrator privileges.
**The `LibMagicD3D11*.dll` files shall be next to the `DFR-UI.exe` file.**

3) You can now uninstall Pimax Play.

## Special thanks

- Tymon Lindell (Ridge): Adding support for the Bigscreen Beyond 2e.
- VanishedMC: Beta testing on Bigscreen Beyond 2e and with Baballonia.
- Bevergames2018: Improving support for Baballonia.
- James H (Prohurtz): Adding support for the EyeTrackVR application.