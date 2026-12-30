param(
 [Parameter(Mandatory)]
 [ValidatePattern('^(v[0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z-]+(\.[0-9A-Za-z-]+)*)?|build-[a-f0-9]{40})$')]
 [string]$Version
)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
.\Build.ps1
$work = Join-Path 'lab-webview' ([guid]::NewGuid().ToString())
$stage = Join-Path $work 'package'
$test = Join-Path $work 'extracted'
$dist = 'lab-webview/dist'
New-Item -ItemType Directory -Force -Path $stage,$dist | Out-Null
# Never copy the entire build directory. It can contain local settings.
foreach ($file in @('StationLite.exe','Instalar.cmd','Microsoft.Web.WebView2.Core.dll',
 'Microsoft.Web.WebView2.WinForms.dll','WebView2Loader.dll','LICENSE-StationLite.txt','LICENSE.txt')) {
 Copy-Item -LiteralPath "Integrado/$file" -Destination $stage
}
Copy-Item README.md $stage
New-Item -ItemType Directory "$stage/docs" | Out-Null
Copy-Item docs/aurora.png,docs/winamp.png "$stage/docs"
$name = "StationLite-$Version-win-x64.zip"
Compress-Archive -Path "$stage/*" -DestinationPath "$work/$name"
Expand-Archive -LiteralPath "$work/$name" -DestinationPath $test
foreach ($skin in @('--test','--test aurora')) {
 $p = Start-Process -FilePath "$test/StationLite.exe" -ArgumentList $skin -PassThru -WindowStyle Hidden
 if (!$p.WaitForExit(60000)) { $p.Kill(); throw "Timeout ($skin)" }
 if ($p.ExitCode -ne 0) { throw "Test failed ($skin): $($p.ExitCode)" }
 Write-Host "Passed $skin"
}
$hash = (Get-FileHash "$work/$name" -Algorithm SHA256).Hash
"$hash  $name`n" | Set-Content "$work/$name.sha256" -Encoding ASCII -NoNewline
Copy-Item "$work/$name","$work/$name.sha256" -Destination $dist -Force
.\Build-Installer.ps1 -Version $Version -Payload $test -Output $dist
