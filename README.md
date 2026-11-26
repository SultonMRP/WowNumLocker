# WoW NumLocker

Windows system-tray app that keeps **NumLock on** while World of Warcraft is running. Made for numpad keybinds so you do not have to keep checking the NumLock light.

**Author:** SultonMRP  
**Company:** Sulton Systems  
**License:** [MIT](LICENSE) — free to use, copy, modify, and share however you want.

## Contributors

- **SultonMRP** — project author
- **Cursor Grok 4.6** — implementation (app, installer, GitHub release)

## Download

Get binaries from [Releases](https://github.com/SultonMRP/WowNumLocker/releases):

| File | What it is |
| --- | --- |
| `WoW-NumLocker-Setup.exe` | Installer. Asks for the folder (default `C:\Program Files\WoW NumLocker`) and whether to start with Windows. |
| `WoW Numlocker.exe` | Portable tray app. No install. Self-contained (no extra .NET files). |

Use whichever you prefer.

## What it does

- Gold tray icon while waiting, green when a WoW window is open and NumLock is on.
- Once a second: if a World of Warcraft window is open and NumLock is off, turn NumLock on.
- Right-click the tray icon to enable/disable or Exit. Left-click also toggles enable/disable. While disabled, the rest of the loop is skipped.
- Detects the game from the window (class `GxWindowClass` / title `World of Warcraft`). It does not open `Wow.exe` or Battle.net.
- Only one copy runs at a time.

This is not an overlay or clicker. It does not read or write game memory.

If NumLock will not toggle because WoW was started as Administrator, start WoW NumLocker as Administrator too (Windows UIPI).

## Build from source (Visual Studio Code)

Needs the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```text
dotnet publish -c Release
```

Portable exe: `bin\Release\net8.0-windows\win-x64\publish\WoW Numlocker.exe`

Installer (needs [Inno Setup 6](https://jrsoftware.org/isinfo.php)):

```text
winget install --id JRSoftware.InnoSetup -e
powershell -File build-installer.ps1
```

Or in VS Code: **Tasks: Run Task** → `publish-exe` / `build-installer`.
