# LinkVault Portable 11
Windows x64 · Source preview 0.11.0.0 · CodeWerk Studio

**[Download the source ZIP](https://github.com/milleran41/MyLinks/raw/refs/heads/main/LinkVault-Source-11.zip)** · [Русская инструкция](PORTABLE-RU.txt) · [Privacy](PORTABLE-PRIVACY.md)

Extract the source archive and follow `LinkVault-Source/BUILD.txt`. The archive contains the C# host, HTML interface, icon, configuration and license notices.

This directory contains source code. The repository’s HTML download is the separate browser edition. The Windows application requires .NET Framework 4.8 and Microsoft Edge WebView2 Runtime. Follow the build instructions and keep the configuration file and all three WebView2 DLLs alongside the built executable in a writable folder.

## Using the library
Paste a URL into an empty row. Add a note in Description. Hover to read a long note. Click a link to open it in your default browser. In Preview mode the eye opens a separate private WebView2 window. Websites receive a live request. Text mode hides the preview controls.

Use + to add a category and double-click its title to rename it. Drag the number to reorder a row. Right-click a number to remove that row. Duplicate URLs are highlighted within the current category.

## Keep a backup
Local edits are stored in the WebView2 profile. Save writes `links.compact.json` in the backup directory. The previous snapshot is retained in `links.compact.previous.json`. Timed backups only run while the app is open. Keep a separate JSON export outside the application folder. Import and restore replace the current library. Legacy images are skipped.

Do not commit the data directory, personal exports or the WebView2 profile. Respect operating system security warnings.
