# Umbra Screen Saver

An eclipse ringed by orbiting code, a downpour of green characters, a sea of glowing glyphs and a flight through a spiral of light. Umbra draws all four scenes in real time with WebGL 2 and generates its stereo soundtrack with Web Audio.

**[Download for Windows x64](https://github.com/picmax/umbra-screen-saver/releases/latest/download/Umbra-Screen-Saver-Windows-x64.zip)** · [Install](INSTALL.md) · [Build from source](BUILD.md) · [Releases](https://github.com/picmax/umbra-screen-saver/releases)

[![Animated preview of Eclipse, Downpour, Tidal Field and Slipstream](docs/preview.webp)](https://github.com/picmax/umbra-screen-saver/releases/download/v1.0.0/Umbra-R4-Preview.mp4)

[Download the 24-second preview with sound](https://github.com/picmax/umbra-screen-saver/releases/download/v1.0.0/Umbra-R4-Preview.mp4) · 1280 × 720 · 30 fps · 32.3 MB

## Get started

1. Extract the Windows ZIP to a permanent folder. Keep the three DLLs beside `Umbra.scr`.
2. Right-click `Umbra.scr` and choose **Install**. In Windows **Screen Saver Settings**, select **Umbra** and click **Settings**.
3. Choose a scene or **Rotate all**, set the interval and adjust the sound. Click **Save**, then **Apply** in Windows.

Umbra starts muted and changes scenes every 30 seconds. You can choose any whole number of seconds from 5 to 3,600 or set the time in whole minutes from 1 to 60. The Windows **Wait** setting controls how long the computer stays idle before Umbra starts.

![Umbra settings window with live Eclipse preview, scene selector, rotation interval, volume slider and mute switch](docs/settings.png)

Click the live preview to send a ripple through the scene. Try **Tidal Field** to see individual wave crests catch the light. Move the mouse or press a key to leave full screen.

## Requirements

- Windows 10 or 11 on x64, .NET Framework 4.8 and WebGL 2 graphics
- [Microsoft Edge WebView2 Evergreen Runtime](https://developer.microsoft.com/microsoft-edge/webview2/#download-section)

The prebuilt saver is unsigned. [Installation and troubleshooting](INSTALL.md) covers checking the download, opening the settings without installing, and removing Umbra.

## Inside the project

The [standalone Round 4 animation](src/Umbra-R4.html) runs directly in a WebGL 2 browser. The Windows host uses the same shaders and sound engine with a dedicated settings interface. The [build guide](BUILD.md) explains how to compile, test and package it.

The release includes Microsoft's WebView2 libraries and their accompanying license and notices.
