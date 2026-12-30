param(
 [Parameter(Mandatory)][ValidatePattern('^(v[0-9]+\.[0-9]+\.[0-9]+(-[0-9A-Za-z-]+(\.[0-9A-Za-z-]+)*)?|build-[a-f0-9]{40})$')][string]$Version,
 [string]$Payload,
 [string]$Output
)
$ErrorActionPreference = 'Stop'
if (!$Payload) { $Payload = "$PSScriptRoot\Integrado" }
if (!$Output) { $Output = "$PSScriptRoot\lab-webview\dist" }
$Payload = (Resolve-Path -LiteralPath $Payload).Path
$Output = (New-Item -ItemType Directory -Force -Path $Output).FullName
$cache = (New-Item -ItemType Directory -Force -Path "$PSScriptRoot\lab-webview").FullName
$archive = "$cache\inno673.zip"
if (!(Test-Path -LiteralPath $archive)) {
 curl.exe -fSsL --retry 3 https://api.nuget.org/v3-flatcontainer/tools.innosetup/6.7.3/tools.innosetup.6.7.3.nupkg -o $archive
 if ($LASTEXITCODE) { throw 'Inno Setup download failed' }
}
if ((Get-FileHash $archive).Hash -ne 'F780898E402FF80612CC8D9FCB8C6E02932BD1CB4C900FFDAA31F9341CFB49F4') { throw 'Inno Setup SHA-256 mismatch' }
Expand-Archive $archive -DestinationPath "$cache\inno673" -Force

# Match the four level bars in Station.cs.
Add-Type -AssemblyName System.Drawing
$icon = "$cache\StationLite.ico"
$bmp = New-Object System.Drawing.Bitmap 64,64
$g = [Drawing.Graphics]::FromImage($bmp)
$brush = New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(148,249,195))
try {
 $g.Clear([Drawing.Color]::FromArgb(12,20,22))
 $heights = @(26,44,34,22)
 for ($i=0; $i -lt 4; $i++) { $g.FillRectangle($brush, (10+12*$i), (54-$heights[$i]), 8, $heights[$i]) }
 $stream = [IO.File]::Create($icon)
 try { [Drawing.Icon]::FromHandle($bmp.GetHicon()).Save($stream) } finally { $stream.Dispose() }
} finally { $g.Dispose(); $bmp.Dispose(); $brush.Dispose() }
& "$cache\inno673\tools\ISCC.exe" /Q "/DAppRelease=$Version" "/DPayload=$Payload" "/DSetupIcon=$icon" "/O$Output" "$PSScriptRoot\StationLite.iss"
if ($LASTEXITCODE) { throw 'Installer compilation failed' }
$name = "StationLite-$Version-win-x64-Setup.exe"
$hash = (Get-FileHash "$Output\$name").Hash
"$hash  $name`n" | Set-Content "$Output\$name.sha256" -Encoding ASCII -NoNewline
Write-Host "$Output\$name"
