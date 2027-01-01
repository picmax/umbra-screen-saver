UMBRA     /     Windows screen saver
Round 4  •  x64  •  version 1.0.1

SET UP

1. If you downloaded a ZIP, extract it first. Keep the Umbra folder somewhere
   permanent, such as your Documents folder. Leave the three DLL files beside
   Umbra.scr. It contains the student's live Round 4 WebGL animation and score.

2. Right-click Umbra.scr and choose Install. In Screen Saver Settings, select
   Umbra and click Settings to open its controls. If the Windows dialog doesn't
   appear, search Start for "Change screen saver" and open it.

3. Choose your scene and sound options, then click Save. Back in Windows,
   set the Wait time and click Apply. Leave this folder in place while Umbra
   is selected. The Wait time controls when the saver starts.

To configure without installing, hold Shift and right-click Umbra.scr, then
choose Copy as path. Press Windows+R, paste the quoted path, append a space
and /c after the closing quote and press Enter. Example:
   "C:\Users\YourName\Documents\Umbra Screen Saver\Umbra.scr" /c

SCENES AND SOUND

• Choose Eclipse, Downpour, Tidal Field or Slipstream to stay in one scene.
  Rotate all cycles through the scenes in that order.
• Choose an interval of 5–3,600 seconds or 1–60 whole minutes. The default is
  30 seconds. The transition fits inside the chosen interval.
• Mute starts on. Switch it off to hear the original score. Volume changes
  only Umbra. Adjusting the slider while muted keeps the sound off.
• Click the animation inside Configure to create a ripple. In full-screen mode,
  move the pointer, click, tap or press a key to exit. A full-screen test returns
  to Configure. The small Windows preview always stays silent.
• Save stores preferences for this Windows account. Cancel discards edits.
  Sound plays from one instance, even when multiple displays are in use.

REQUIREMENTS AND REMOVAL

Designed for 64-bit Windows 10/11 with .NET Framework 4.8, the Microsoft Edge
WebView2 Evergreen Runtime and WebGL 2 graphics. The included WebView2 SDK
libraries are from Microsoft. The custom Umbra.scr executable is unsigned.
If Windows security blocks the app, leave protection on and review the alert.

Windows command modes are /c for Configure, /s for full screen and /p HWND
for an embedded preview supplied by Windows.

To remove it, choose another screen saver or None in Windows and click Apply.
Close the preview and configuration windows, then delete the Umbra folder.
Preferences and the local WebView2 profile are in
%LOCALAPPDATA%\UmbraScreenSaver. Delete that folder too if you want to
remove the saved settings and cache.

The accompanying WebView2 license and notices apply to the Microsoft libraries.
