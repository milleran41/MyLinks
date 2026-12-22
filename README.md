# LinkVault Portable 11

**CodeWerk Studio · Windows 11 x64 · Version 0.11.0.0**

[![Download Portable 11](https://img.shields.io/badge/Download-Windows%20x64-16804b?style=for-the-badge)](https://github.com/milleran41/MyLinks/releases/download/portable-0.11.0.0/LinkVault-Portable-11-win-x64.zip) [![Source ZIP](https://img.shields.io/badge/Source-ZIP-2563eb?style=for-the-badge)](https://github.com/milleran41/MyLinks/releases/download/portable-0.11.0.0/LinkVault-Source-11.zip)

[Release and checksums](https://github.com/milleran41/MyLinks/releases/tag/portable-0.11.0.0) · [SHA-256](<https://github.com/milleran41/MyLinks/releases/download/portable-0.11.0.0/SHA256SUMS.txt>) · [Русская инструкция](PORTABLE-RU.txt) · [Microsoft Store](https://apps.microsoft.com/store/detail/9N41RW4QRZTK?cid=DevShareMCLPCS)

LinkVault Portable 11 is a free Windows link organizer. Save links and notes, arrange records by category and preview live websites in a separate window. The portable ZIP contains the ready-to-run application.

## Run on Windows

1. Download the [portable ZIP](https://github.com/milleran41/MyLinks/releases/download/portable-0.11.0.0/LinkVault-Portable-11-win-x64.zip).
2. Extract the entire `LinkVault` folder to a writable location.
3. Run `LinkVault.exe` from that folder. Keep the configuration and WebView2 libraries alongside it.

Requires Windows 11 x64, .NET Framework 4.8 and Microsoft Edge WebView2 Runtime. The executable is unsigned.

## Features

![LinkVault Portable 11 — interface](portable-11-clean.png)

- **Preview** mode with an eye button that opens the live website in a separate WebView2 window.
- **Text only** mode for a compact list of links and descriptions.
- Categories, drag-to-reorder rows, duplicate highlighting and 22 interface languages.
- Save and restore backups, automatic backups while the app is running, and JSON import/export.

## Local data and backup

`LinkVault_Data` is created next to `LinkVault.exe`. The working library is stored in its WebView2 profile. Save writes `links.compact.json` and keeps the previous snapshot as `links.compact.previous.json` in the selected backup folder (the data directory by default). Keep independent JSON exports for migration and recovery. Restoring or importing replaces the current library. Earlier screenshots and image-only rows are skipped when imported.

[Full portable guide](PORTABLE.md) · [Portable privacy](PORTABLE-PRIVACY.md)

## Source and build

The verified source files are in [Source/](Source/), including [BUILD.txt](Source/BUILD.txt) and [licenses](Source/licenses/). Download the [source archive](https://github.com/milleran41/MyLinks/releases/download/portable-0.11.0.0/LinkVault-Source-11.zip) separately. Build with C# WinForms, .NET Framework 4.8 targeting assemblies and Microsoft.Web.WebView2 **1.0.2903.40**, using the x64 configuration documented in BUILD.txt.

## Earlier browser edition and Microsoft Store

The earlier browser edition remains available at [LinkVault.html](https://milleran41.github.io/MyLinks/LinkVault.html). Its browser storage is separate from the portable program. Existing releases are preserved in [GitHub Releases](https://github.com/milleran41/MyLinks/releases). The [Microsoft Store listing](https://apps.microsoft.com/store/detail/9N41RW4QRZTK?cid=DevShareMCLPCS) is a separate distribution channel. Its package version has not been verified against Portable 11.

[MIT license](LICENSE) · [Privacy](PRIVACY.md)
