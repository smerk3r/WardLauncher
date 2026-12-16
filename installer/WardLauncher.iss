#define AppName "WardLauncher"
#define AppVersion "0.1.0"
[Setup]
AppId={{A4D10B91-8A62-4A9D-A1D7-8E1B4F7C2D31}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=smerk3r
DefaultDirName={autopf}\WardLauncher
DefaultGroupName=WardLauncher
UninstallDisplayIcon={app}\WardLauncher.exe
OutputDir=..\Setup
OutputBaseFilename=WardLauncher-Setup
SetupIconFile=..\Assets\ward.ico
ArchitecturesInstallIn64BitMode=x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
[Files]
Source: "..\publish\WardLauncher.exe"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{autodesktop}\WardLauncher"; Filename: "{app}\WardLauncher.exe"; Tasks: desktopicon
Name: "{group}\WardLauncher"; Filename: "{app}\WardLauncher.exe"
[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе"; GroupDescription: "Дополнительные задачи:"; Flags: checkedonce
[Run]
Filename: "{app}\WardLauncher.exe"; Description: "Запустить WardLauncher"; Flags: postinstall nowait skipifsilent
