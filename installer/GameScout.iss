; Inno Setup script for GameScout. Saved as UTF-8 with a byte-order mark: Inno Setup reads a file
; without one as ANSI, which would garble the publisher name.
; Packages the published output (see docs/RELEASING.md) into GameScoutSetup-<version>.exe.
; Build with:  iscc /DAppVersion=0.3.0 installer\GameScout.iss
; Requires the app to be published first to: publish\  (self-contained win-x64).

#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif

#define AppName "GameScout"
#define AppPublisher "Lukáš Krejčí"
#define AppExe "GameScout.exe"
#define AppProcess "GameScout"
#define AppUrl "https://github.com/lukr-99/GameScout"

[Setup]
AppId={{7C7F5B9E-2E2E-4B7E-9C2A-2A6E5F4D1A20}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppSupportURL={#AppUrl}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
OutputDir=dist
OutputBaseFilename=GameScoutSetup-{#AppVersion}
SetupIconFile=..\src\GameScout.App\Assets\gamescout.ico
UninstallDisplayIcon={app}\{#AppExe}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
; Per-user install: no admin prompt, matches the app's HKCU startup registration.
PrivilegesRequired=lowest
ArchitecturesInstallIn64BitMode=x64compatible
; Close a running GameScout before replacing its files. The app also exits on its own right after it
; starts an update, so this is the safety net.
CloseApplications=yes
RestartApplications=no
CloseApplicationsFilter={#AppExe}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
; Everything produced by `dotnet publish ... -o publish`.
Source: "..\publish\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion

[Icons]
Name: "{userprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"; AppUserModelID: "GameScout.App"
Name: "{userdesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; AppUserModelID: "GameScout.App"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\App Paths\{#AppExe}"; ValueType: string; ValueName: ""; ValueData: "{app}\{#AppExe}"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\App Paths\{#AppExe}"; ValueType: string; ValueName: "Path"; ValueData: "{app}"

[InstallDelete]
; Remove the nested v0.1 shortcut layout when upgrading.
Type: files; Name: "{userprograms}\{#AppName}\{#AppName}.lnk"
Type: dirifempty; Name: "{userprograms}\{#AppName}"

[Run]
Filename: "{app}\{#AppExe}"; Description: "Launch GameScout"; Flags: nowait postinstall skipifsilent
; An in-app update runs Setup with /SILENT. The entry above skips silent runs, so this one starts
; the updated app again; it never runs in an interactive install.
Filename: "{app}\{#AppExe}"; Flags: nowait; Check: WizardSilent

[UninstallRun]
; CloseApplications only applies to Setup. The uninstaller closes nothing, so a running tray app
; would keep its files open. Stop only the copy that runs from {app}, and wait for it to exit.
; Inno Setup turns {{ into { in a parameter but leaves }} unchanged, so the script block closes
; with a single }.
Filename: "{sys}\WindowsPowerShell\v1.0\powershell.exe"; Parameters: "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command ""$p = @(Get-Process -Name '{#AppProcess}' -ErrorAction SilentlyContinue | Where-Object {{ $_.Path -eq '{app}\{#AppExe}' }); $p | Stop-Process -Force; $p | Wait-Process -Timeout 10 -ErrorAction SilentlyContinue"""; Flags: runhidden waituntilterminated; RunOnceId: "StopRunningApp"
