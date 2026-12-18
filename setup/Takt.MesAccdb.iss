; Takt.MesAccdb — Inno Setup 7 安装脚本（内含 win-x86 / win-x64 / win-arm64，安装时按本机架构选用）
; MyAppName / MyAppVersion 由 package.bat 从 Directory.Build.props 传入
#ifndef MyAppVersion
  #define MyAppVersion "0.1.0.0"
#endif
#ifndef MyAppName
  #define MyAppName "生产数据"
#endif

#define MyAppPublisher "节拍科技有限公司"
#define MyAppExeName "Takt.Wpf.exe"
#define MyAppId "{{C8D1F4A6-2B7E-4C90-A5F3-9E1D6B8C4A20}"

[Setup]
AppId={#MyAppId}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppCopyright=Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。
DefaultDirName={autopf}\Takt\MesAccdb
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\artifacts\setup
OutputBaseFilename=Takt.MesAccdb-Setup-{#MyAppVersion}
SetupIconFile=..\src\Takt.Wpf\Assets\takt-accdb.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x86compatible x64compatible arm64
ArchitecturesInstallIn64BitMode=x64compatible arm64
MinVersion=10.0.19041
VersionInfoVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoCopyright=Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。
VersionInfoProductName={#MyAppName}

[Languages]
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; 安装包内含三架构；运行时只解压当前机器对应的一套
Source: "..\artifacts\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Check: TaktInstallX64
Source: "..\artifacts\publish\win-x86\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Check: TaktInstallX86
Source: "..\artifacts\publish\win-arm64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Check: TaktInstallArm64

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function TaktInstallArm64: Boolean;
begin
  Result := IsARM64;
end;

function TaktInstallX64: Boolean;
begin
  Result := IsX64Compatible and (not IsARM64);
end;

function TaktInstallX86: Boolean;
begin
  Result := (not IsX64Compatible) and (not IsARM64);
end;
