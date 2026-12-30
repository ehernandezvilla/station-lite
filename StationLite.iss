[Setup]
AppId=StationLite.Windows.x64
AppName=Station Lite
AppVersion={#AppRelease}
AppPublisher=Station Lite
AppPublisherURL=https://github.com/ehernandezvilla/station-lite
AppSupportURL=https://github.com/ehernandezvilla/station-lite/issues
DefaultDirName={localappdata}\StationLite\Integrado
DefaultGroupName=Station Lite
DisableProgramGroupPage=yes
DisableWelcomePage=no
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
UninstallDisplayIcon={app}\StationLite.ico
SetupIconFile={#SetupIcon}
OutputBaseFilename=StationLite-{#AppRelease}-win-x64-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
RestartApplications=no
AllowNoIcons=yes
UsePreviousLanguage=yes
VersionInfoDescription=Station Lite Setup
VersionInfoCompany=Station Lite
VersionInfoProductName=Station Lite
VersionInfoProductTextVersion={#AppRelease}

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
spanish.Framework=Station Lite necesita .NET Framework 4.8. Instálalo antes de continuar.
english.Framework=Station Lite requires .NET Framework 4.8. Install it before continuing.
spanish.WebView=La reproducción en este PC requiere Microsoft Edge WebView2 Runtime. Puedes instalarlo desde el sitio de Microsoft.
english.WebView=Local playback requires Microsoft Edge WebView2 Runtime. You can install it from Microsoft.
spanish.GetWebView=Abrir la página de descarga de WebView2
english.GetWebView=Open the WebView2 download page

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Payload}\StationLite.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\WebView2Loader.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\Microsoft.Web.WebView2.Core.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\Microsoft.Web.WebView2.WinForms.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Payload}\LICENSE-StationLite.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SetupIcon}"; DestDir: "{app}"; DestName: "StationLite.ico"; Flags: ignoreversion

[Icons]
Name: "{userprograms}\Station Lite"; Filename: "{app}\StationLite.exe"; WorkingDir: "{app}"; IconFilename: "{app}\StationLite.ico"
Name: "{userdesktop}\Station Lite"; Filename: "{app}\StationLite.exe"; WorkingDir: "{app}"; IconFilename: "{app}\StationLite.ico"; Tasks: desktopicon

[Run]
Filename: "https://developer.microsoft.com/microsoft-edge/webview2/"; Description: "{cm:GetWebView}"; Flags: shellexec postinstall skipifsilent unchecked; Check: NeedsWebView
Filename: "{app}\StationLite.exe"; Description: "{cm:LaunchProgram,Station Lite}"; WorkingDir: "{app}"; Flags: nowait postinstall skipifsilent

[Code]
function NeedsWebView: Boolean;
var
  Key, V: String;
begin
  Key := 'Software\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}';
  Result := not ((RegQueryStringValue(HKLM32, Key, 'pv', V) and (V <> '') and (V <> '0.0.0.0')) or
    (RegQueryStringValue(HKCU, Key, 'pv', V) and (V <> '') and (V <> '0.0.0.0')));
end;

function InitializeSetup: Boolean;
var
  Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM32, 'Software\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release) and (Release >= 528040);
  if not Result then
    SuppressibleMsgBox(ExpandConstant('{cm:Framework}'), mbError, MB_OK, IDOK)
  else if NeedsWebView then
    SuppressibleMsgBox(ExpandConstant('{cm:WebView}'), mbInformation, MB_OK, IDOK);
end;
