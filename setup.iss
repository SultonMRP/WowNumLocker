#define MyAppName "WoW NumLocker"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Sulton Systems"
#define MyAppAuthor "SultonMRP"
#define MyAppExeName "WoW Numlocker.exe"

[Setup]
AppId={{8F3C6E21-4B9A-4D7E-9C12-A1B0E5D84F27}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL=
AppCopyright=Copyright © {#MyAppPublisher}
AppMutex=Local\WoWNumlocker.SingleInstance
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableDirPage=no
AlwaysShowDirOnReadyPage=yes
DisableProgramGroupPage=yes
OutputDir=installer
OutputBaseFilename=WoW-NumLocker-Setup
SetupIconFile=app.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Messages]
SelectDirDesc=Where should {#MyAppName} be installed?
SelectDirLabel3=Setup will install {#MyAppName} into this folder. Click Browse if you want a different location.
WizardSelectDir=Install location
WizardSelectTasks=Extra options
SelectTasksDesc=Should {#MyAppName} start with Windows?
SelectTasksLabel2=Choose whether to run {#MyAppName} when you log on, and whether to add a desktop shortcut.

[Tasks]
Name: "startup"; Description: "Yes, run {#MyAppName} when Windows starts (at logon)"; GroupDescription: "Start with Windows:"; Flags: unchecked
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Shortcuts:"; Flags: unchecked

[Files]
Source: "bin\Release\net8.0-windows\win-x64\publish\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
Root: HKLM; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "WoW NumLocker"; ValueData: """{app}\{#MyAppExeName}"""; Flags: uninsdeletevalue; Tasks: startup

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName}"; Flags: nowait postinstall skipifsilent
