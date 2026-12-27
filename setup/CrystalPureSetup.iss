; CrystalPure - Inno Setup 6 Kurulum Sihirbazı Betiği
; YMH219 Nesne Tabanlı Programlama - Fırat Üniversitesi Yazılım Mühendisliği

#define MyAppName "CrystalPure Su Arıtma Otomasyonu"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "CrystalPure Yazılım"
#define MyAppExeName "CrystalPure.UI.exe"

[Setup]
AppId={{8F6C3B40-5D29-4A78-9C1E-9E2E1D7A4F21}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\CrystalPure
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
OutputDir=..\dist
OutputBaseFilename=CrystalPureSetup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek Görevler:"

[Files]
Source: "..\dist\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{#MyAppName} uygulamasını şimdi başlat"; Flags: nowait postinstall skipifsilent
