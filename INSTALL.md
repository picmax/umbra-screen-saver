# Install Umbra on Windows

## Download and check the package

Use the **Umbra-Screen-Saver-Windows-x64.zip** file on the [latest release](https://github.com/picmax/umbra-screen-saver/releases/latest). The source archives are for [building the app](BUILD.md).

The saver runs on Windows 10 and 11 x64 with .NET Framework 4.8, [Microsoft Edge WebView2 Evergreen Runtime](https://developer.microsoft.com/microsoft-edge/webview2/#download-section) and a GPU driver that supports WebGL 2. Python is only used to build from source.

A screen saver is an executable. Umbra is unsigned. To check your download, open PowerShell in the folder containing the ZIP and run

```powershell
Get-FileHash -Algorithm SHA256 .\Umbra-Screen-Saver-Windows-x64.zip
```

Compare the result with the ZIP's entry in `SHA256SUMS.txt` on the same release. If the hashes differ or security software blocks the file, stop and review the alert. Leave Windows security enabled.

## Install and configure

1. Choose **Extract All** and put the **Umbra Screen Saver** folder in a permanent location, such as Documents. Keep `Umbra.scr`, `Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll` and `WebView2Loader.dll` together. Windows may hide the `.scr` extension.
2. Right-click **Umbra.scr**, then choose **Install**. On Windows 11 you may need **Show more options**. If the dialog doesn't appear, open Start and search for **Change screen saver**.
3. In **Screen Saver Settings**, select **Umbra** and click **Settings**. It's fine if the file's right-click menu only offers **Install**.
4. Choose a scene, rotation interval and sound settings. Click **Full-screen preview** to test them. Move the pointer, click or press a key to return. Choose **Save** to keep your changes or **Cancel** to discard them.
5. Back in Windows, choose the **Wait** time and your preferred sign-in option. Click **Apply**, then **OK**.

Windows controls the idle timeout and sign-in on resume. See [Configure a screen saver in Windows](https://support.microsoft.com/en-gb/windows/experience/configure-a-screen-saver-in-windows).

## Try it without installing

Hold Shift and right-click `Umbra.scr`, choose **Copy as path**, press **Win + R**, paste the path, and append a space and `/c` after the closing quote. Press Enter. For example, if the folder is under Documents, the command may look like this

```text
"C:\Users\YourName\Documents\Umbra Screen Saver\Umbra.scr" /c
```

The same command with `/s` starts the saver immediately. Windows supplies the parent window handle for the small `/p HWND` preview.

## Controls

| Setting | Behavior |
| --- | --- |
| Scene | Stay in Eclipse, Downpour, Tidal Field or Slipstream, or rotate through all four in that order. |
| Change scene every | Available in Rotate all. Choose 5 to 3,600 seconds or 1 to 60 minutes. The default is 30 seconds. Each interval includes the transition. |
| Volume | Adjust Umbra from 0% to 100%. The default level is 30%. This leaves the Windows system volume unchanged. |
| Mute | Starts on. Adjusting the volume while muted preserves mute. Switch it off to hear the music. |
| Live preview | Click the scene to create a ripple. The miniature preview in Windows stays silent. |

## Troubleshooting

- **No sound.** Turn off Mute, raise Volume and try Full-screen preview. Check the Windows volume mixer and output device. Umbra plays one soundtrack across multiple displays.
- **Blank window or runtime error.** Confirm all three DLLs are next to the extracted saver. Check WebView2 Runtime and your graphics driver. The SDK libraries ship in the ZIP. Windows needs the Evergreen Runtime installed separately.
- **The saver stopped appearing after a move.** Reinstall it from its new permanent folder and confirm the Windows selection.
- **The display turns off before Umbra starts.** Compare the Windows display sleep timeout with the screen saver's Wait time.

## Update or remove

**Upgrading from 1.0.0 to 1.0.1** — Close the saver, its settings and the Windows preview. Extract the new ZIP and replace `Umbra.scr` in your current Umbra folder. The three DLLs are unchanged. Keeping the same path preserves the Windows selection. Your saved preferences stay in place.

Select another screen saver or **None** in Windows and click **Apply**. Close all preview and settings windows. You can now remove the old folder. To update, extract the new release and follow the installation steps.

Umbra stores per-user preferences in `%LOCALAPPDATA%\UmbraScreenSaver\settings.txt` and WebView2 profile data under `%LOCALAPPDATA%\UmbraScreenSaver\Runtime`. Keep these to preserve settings across upgrades. For a complete removal, delete the UmbraScreenSaver data folder after closing Umbra.
