WoW Numlocker - Visual Studio Code project
Author: SultonMRP
Company: Sulton Systems
Contributors: SultonMRP; Cursor Grok 4.6 (implementation)

What it does:
- Lives in the system tray (gold icon idle, green when a WoW window is open and NumLock is on).
- Each second: if a World of Warcraft window is open, check NumLock; if it is off, turn it on.
- It does not send keys or messages into the game. It never opens Wow.exe or Battle.net.
- Right-click the tray icon: toggle on/off, or Exit.
- Left-click the tray icon: same toggle.
- Only one copy of the app will run at a time.

How to compile the installer (VS Code does not include an installer wizard; this project uses Inno Setup):
1. One-time: Tasks: Run Task → install-inno-setup
   (or: winget install --id JRSoftware.InnoSetup -e)
2. Tasks: Run Task → build-installer
3. Setup file:

   installer\WoW-NumLocker-Setup.exe

The installer asks for the folder (default C:\Program Files\WoW NumLocker; Browse for a different location) and asks whether to run at Windows logon.

How to compile a single-file exe (runtime included):
1. Open this folder in Visual Studio Code.
2. Press Ctrl+Shift+P, run "Tasks: Run Task", choose "publish-exe".
   Or from a terminal:

   dotnet publish -c Release

3. The exe is here:

   bin\Release\net8.0-windows\win-x64\publish\WoW Numlocker.exe

That file includes the .NET 8 Windows runtime. Copy just that exe — you do not need extra DLLs next to it, and the PC you run it on does not need .NET installed.

The exe is large (tens of MB) because the runtime is inside it. That is expected.

Debug build (Ctrl+Shift+B) still uses the .NET SDK on this machine and is not a single file.

This is not an overlay, not a clicker, and it does not read or write game memory. If NumLock still will not toggle because WoW was started as Administrator, start "WoW Numlocker.exe" as Administrator too (Windows UIPI, not anti-cheat).
