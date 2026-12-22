# LinkVault Portable 11

Windows 11 x64 · Version 0.11.0.0 · CodeWerk Studio

[Download portable ZIP](https://github.com/milleran41/MyLinks/releases/download/portable-0.11.0.0/LinkVault-Portable-11-win-x64.zip) · [Download source ZIP](https://github.com/milleran41/MyLinks/releases/download/portable-0.11.0.0/LinkVault-Source-11.zip) · [SHA-256](https://github.com/milleran41/MyLinks/releases/download/portable-0.11.0.0/SHA256SUMS.txt) · [Русская инструкция](PORTABLE-RU.txt) · [Privacy](PORTABLE-PRIVACY.md)

## Getting started

Extract the complete `LinkVault` folder to a writable location and open `LinkVault.exe`. Keep `LinkVault.exe.config`, the three WebView2 DLLs and the licenses directory alongside it. Requires .NET Framework 4.8 and Microsoft Edge WebView2 Runtime. The executable is unsigned.

## Using the library

Paste a URL into an empty row and add a description. Click a link to open it in your default browser. In Preview mode the eye opens a separate private WebView2 window and sends a live request to the site. Text only mode hides the preview controls. Use + to add a category, double-click its title to rename it, drag a row by its number and use the row menu to remove it. Duplicate URLs are highlighted within a category. The interface supports 22 languages.

## Data and backups

Local edits are stored in the `LinkVault_Data/Profile` directory alongside the executable. Save writes `links.compact.json` in the backup directory (LinkVault_Data by default). The previous snapshot is retained in `links.compact.previous.json`. Automatic backups run while the app is open. Keep a separate JSON export outside the application folder. Import and restore replace the current library. Legacy images are skipped.

## Building from source

Extract the source ZIP or use [Source/](Source/). Follow [BUILD.txt](Source/BUILD.txt) using .NET Framework 4.8 targeting assemblies and Microsoft.Web.WebView2 1.0.2903.40 from official NuGet. The source archive includes C# host code, HTML interface, original icon, configuration and licenses.
