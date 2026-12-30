$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force -Path lab-webview,Integrado | Out-Null
Push-Location lab-webview
try {
 $version="1.0.4402.50"
 if(!(Test-Path sdk.zip)){
  curl.exe -fsS "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -o sdk.zip
 }
 if((Get-FileHash sdk.zip).Hash -ne 'CE932A5FC2E49A050839434EEC3D31F8FF0B7CB8E2FFCC79CB541B256F4B1F2B'){throw 'SDK hash'}
 Expand-Archive sdk.zip -DestinationPath sdk -Force
 Copy-Item sdk/lib/net462/Microsoft.Web.WebView2.Core.dll,sdk/lib/net462/Microsoft.Web.WebView2.WinForms.dll,sdk/runtimes/win-x64/native/WebView2Loader.dll ../Integrado -Force
 Copy-Item sdk/LICENSE* ../Integrado -Force
} finally {Pop-Location}
$compiler="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$refs=@('/nologo','/platform:x64','/optimize+','/lib:Integrado','/r:Microsoft.Web.WebView2.Core.dll','/r:Microsoft.Web.WebView2.WinForms.dll','/r:System.Net.Http.dll','/r:System.Web.Extensions.dll','/r:System.Security.dll')
& $compiler @refs /target:winexe /define:EMBED /out:Integrado/StationLite.exe Station.cs Library.cs Levels.cs Embedded.cs Language.cs
if($LASTEXITCODE){throw 'Compile'}
& $compiler @refs /define:EMBED,BENCH /out:Integrado/Medir.exe Station.cs Library.cs Levels.cs Embedded.cs Language.cs Bench.cs
if($LASTEXITCODE){throw 'Benchmark'}
Copy-Item Instalar-integrado.cmd Integrado/Instalar.cmd -Force
Copy-Item LICENSE Integrado/LICENSE-StationLite.txt -Force
