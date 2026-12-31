"""Build the x64 Umbra screen saver on Windows using only Python's standard library."""

import argparse
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import sys
import urllib.request
import zipfile


ROOT = Path(__file__).resolve().parent
SRC = ROOT / "src"
BUILD = ROOT / "build"
RELEASE = ROOT / "dist" / "Umbra Screen Saver"
PACKAGE = ROOT / "dist" / "Umbra-Screen-Saver-Windows-x64.zip"
VERSION = "1.0.2903.40"
NUGET = f"microsoft.web.webview2.{VERSION}.nupkg"
URL = f"https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/{VERSION}/{NUGET}"
SDK_SHA256 = "ef128016dd1e51c59178c827ed5b8aa3322c57afa8675d930f8109505542ad74"
LIBS = {
    "Microsoft.Web.WebView2.Core.dll": "lib/net462/Microsoft.Web.WebView2.Core.dll",
    "Microsoft.Web.WebView2.WinForms.dll": "lib/net462/Microsoft.Web.WebView2.WinForms.dll",
    "WebView2Loader.dll": "runtimes/win-x64/native/WebView2Loader.dll",
    "WebView2-LICENSE.txt": "LICENSE.txt",
    "WebView2-NOTICE.txt": "NOTICE.txt",
}


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def restore_sdk(offline):
    package = offline or BUILD / NUGET
    if not package.is_file() and not offline:
        print(f"Downloading {URL}", flush=True)
        tmp = BUILD / (NUGET + ".part")
        try:
            with urllib.request.urlopen(URL, timeout=60) as response, tmp.open("wb") as out:
                shutil.copyfileobj(response, out)
            if digest(tmp) != SDK_SHA256:
                raise ValueError("WebView2 download failed its SHA-256 check.")
            tmp.replace(package)
        finally:
            tmp.unlink(missing_ok=True)
    if digest(package) != SDK_SHA256:
        raise ValueError(f"Unexpected WebView2 SDK hash for {package}. Expected {SDK_SHA256}.")
    with zipfile.ZipFile(package) as z:
        for name, member in LIBS.items():
            (BUILD / name).write_bytes(z.read(member))


def render_page():
    """Reuse the original GLSL and music, replacing the interactive browser UI."""
    raw = (SRC / "Umbra-R4.html").read_text(encoding="utf-8-sig")

    def section(start, stop):
        pos = raw.index(start)
        return raw[pos:raw.index(stop, pos)]

    engine = "".join([
        section("const TAU = Math.PI", "/* ---------------- main loop"),
        section("/* ---------------- audio", "function updateSoundUI"),
        section("const PENTA =", "document.addEventListener('visibilitychange"),
        (SRC / "player.js").read_text(encoding="utf-8"),
    ])
    replacements = {
        "window.innerWidth": "stage.clientWidth",
        "window.innerHeight": "stage.clientHeight",
        "'UMBRA needs WebGL2. Please open in a current Chrome or Edge.'":
            "'WebGL 2 is unavailable. Check your graphics driver and Microsoft Edge WebView2 Runtime.'",
        "(!soundOn || document.hidden) ? 0.0001 : (S.paused ? 0.15 : 0.9)":
            "(!soundOn || document.hidden) ? 0 : volumeLevel()",
        "const dpr = window.devicePixelRatio || 1;":
            "const dpr = tiny?1:window.devicePixelRatio||1;",
    }
    for old, new in replacements.items():
        if old not in engine:
            raise ValueError(f"Source adapter could not find {old!r}. Check Umbra-R4.html.")
        engine = engine.replace(old, new)
    template = (SRC / "view.html").read_text(encoding="utf-8")
    if template.count("/*ENGINE*/") != 1 or template.count("/*OPTIONS*/") != 1:
        raise ValueError("Invalid view.html template.")
    (BUILD / "page.html").write_text(template.replace("/*ENGINE*/", engine), encoding="utf-8")


def compile_app(compiler, destination, tests=False):
    destination.mkdir(parents=True, exist_ok=True)
    target = destination / ("Check.exe" if tests else "Umbra.scr")
    args = [
        str(compiler), "/nologo", "/target:winexe", "/platform:x64", "/optimize+",
        "/codepage:65001", r"/win32manifest:src\Umbra.manifest", r"/win32icon:src\Umbra.ico",
        "/r:System.Windows.Forms.dll", "/r:System.Drawing.dll", r"/resource:build\page.html,Umbra.html",
        r"/r:build\Microsoft.Web.WebView2.Core.dll", r"/r:build\Microsoft.Web.WebView2.WinForms.dll",
        "/out:" + str(target), r"src\Umbra.cs",
    ]
    if tests:
        args.extend(["/define:TEST", r"tests\Harness.cs"])
    subprocess.run(args, cwd=ROOT, check=True)
    for name in LIBS:
        shutil.copyfile(BUILD / name, destination / name)
    print(f"Built {target}", flush=True)
    return target


def run_tests(compiler):
    test_dir = BUILD / "test"
    check = compile_app(compiler, test_dir, tests=True)
    log = test_dir / "Sandbox" / "tests.log"
    log.unlink(missing_ok=True)
    try:
        result = subprocess.run([str(check)], cwd=test_dir, timeout=90)
    finally:
        report = log.read_text(encoding="utf-8-sig") if log.exists() else ""
        print(report, flush=True)
    if result.returncode or not report.rstrip().endswith("PASS"):
        raise RuntimeError(f"Smoke tests failed. Check {log}.")


def package_release():
    shutil.copyfile(ROOT / "docs" / "README.txt", RELEASE / "README.txt")
    names = ["Umbra.scr", *LIBS, "README.txt"]
    tmp = PACKAGE.with_suffix(".tmp")
    with zipfile.ZipFile(tmp, "w", compression=zipfile.ZIP_DEFLATED) as archive:
        for name in names:
            archive.write(RELEASE / name, f"{RELEASE.name}/{name}")
    with zipfile.ZipFile(tmp) as archive:
        if archive.testzip() is not None or len(archive.namelist()) != len(names):
            raise RuntimeError("ZIP verification failed.")
    tmp.replace(PACKAGE)
    print(f"{digest(PACKAGE)}  {PACKAGE}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--sdk-package", type=Path, help="Use a local WebView2 .nupkg for offline builds.")
    parser.add_argument("--test", action="store_true", help="Run native smoke tests before packaging.")
    args = parser.parse_args()
    if sys.platform != "win32":
        parser.error("Build on a Windows x64 machine.")
    compiler = Path(os.environ["WINDIR"]) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"
    if not compiler.is_file():
        parser.error(f"Install .NET Framework 4.8. Compiler missing at {compiler}.")
    BUILD.mkdir(exist_ok=True)
    restore_sdk(args.sdk_package)
    render_page()
    compile_app(compiler, RELEASE)
    if args.test:
        run_tests(compiler)
    package_release()


if __name__ == "__main__":
    main()
