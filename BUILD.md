# Build Umbra from source

## Prerequisites

Use Windows x64 with .NET Framework 4.8 and Python 3.9 or later. The build uses the Python standard library and the C# compiler at `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`. No Visual Studio project or pip packages are required.

For the optional native tests, use an interactive Windows desktop with WebGL 2 support and the [Microsoft Edge WebView2 Evergreen Runtime](https://developer.microsoft.com/microsoft-edge/webview2/#download-section).

## Build a release

Download the full source ZIP from [Releases](https://github.com/picmax/umbra-screen-saver/releases) and extract it. Alternatively, clone the repository in PowerShell

```powershell
git clone https://github.com/picmax/umbra-screen-saver.git
cd umbra-screen-saver
```

For the exact v1.0.0 sources in a clone, use `git switch --detach v1.0.0`. From the directory containing `build.py`, run

```powershell
python build.py --test
```

If your Python launcher is named `py`, substitute `py -3` for `python`. Use `python build.py` to compile and package without running desktop tests.

The first build fetches the pinned WebView2 SDK from NuGet over HTTPS and verifies the SHA-256 before extracting the required libraries. The compiler embeds the generated page in the screen saver. The build copies the dependencies and Microsoft notices alongside it, checks the ZIP and prints its hash. The script leaves your Windows screen saver selection and timeout alone.

| Output | Purpose |
| --- | --- |
| `dist/Umbra Screen Saver/` | Complete runnable folder. Keep the saver and DLLs together. |
| `dist/Umbra-Screen-Saver-Windows-x64.zip` | Distributable Windows package with installation notes. |
| `build/page.html` | Intermediate page. The native host supplies settings on launch. |
| `build/test/Sandbox/tests.log` | Test report when using `--test`. Look for a final `PASS`. |
| `build/test/Sandbox/window.png` | Settings screenshot from the test harness. |

Follow [INSTALL.md](INSTALL.md) to try the result. Local binaries are unsigned. Compiler metadata and ZIP timestamps can change across builds, so compare the release checksums only against the distributed assets.

## Offline build

Download [Microsoft.Web.WebView2 1.0.2903.40](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.2903.40) on a connected machine and transfer the original NuGet package. Leave the package compressed. Supply its path to the build script

```powershell
python build.py --sdk-package "C:\Packages\microsoft.web.webview2.1.0.2903.40.nupkg" --test
```

The pinned package SHA-256 is `ef128016dd1e51c59178c827ed5b8aa3322c57afa8675d930f8109505542ad74`. If verification fails, check the download and version. An online build caches the package in `build/`. Remove only the cached package if you need the next build to download a fresh copy.

## What the tests cover

The harness builds a separate executable with the `TEST` symbol, uses an isolated preferences folder and mutes the WebView output. It checks command-line parsing, preference validation, the Tidal Field selection, volume gain, preview switching, persistence, Windows child-window attachment and resizing, five-second rotation and keyboard exit.

The harness uses off-screen windows. For a manual check, open the built saver with `/c`, try all scenes, test audio in full screen, check mouse exit and open the Windows preview. Verify any additional monitors on the target computer.

## Source map

| File | Responsibility |
| --- | --- |
| [src/Umbra-R4.html](src/Umbra-R4.html) | Original interactive animation, WebGL shaders and Web Audio score. Open the standalone file in a browser to inspect the original. |
| [src/Umbra.cs](src/Umbra.cs) | WinForms host, WebView2 setup, Windows preview parenting, preferences and exit handling. |
| [src/view.html](src/view.html) | Settings interface, preview canvas and host messages. |
| [src/player.js](src/player.js) | Screen saver clock, rotation, camera drift, ripples and volume behavior. |
| [build.py](build.py) | Dependency verification, HTML assembly, compilation, tests and packaging. |
| [tests/Harness.cs](tests/Harness.cs) | Native smoke tests. |
| [tools/Icon.cs](tools/Icon.cs) | Optional icon generator. The compiled icon and Windows manifest are in `src/`. |

The adapter in `render_page()` locates named sections in the original HTML and applies small host-specific substitutions. If you rename a marker or change a substituted line, update the corresponding selector in `build.py`. To rebuild the icon, run these commands from the source root

```powershell
Push-Location src
try {
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Drawing.dll ..\tools\Icon.cs
    if ($LASTEXITCODE -ne 0) { throw "Icon compilation failed" }
    .\Icon.exe
} finally {
    Pop-Location
}
```

## Distribution

Distribute the complete Windows ZIP. It includes the SDK's `WebView2-LICENSE.txt` and `WebView2-NOTICE.txt` alongside the three Microsoft libraries. The optional README animation and MP4 preview are separate from runtime rendering.
