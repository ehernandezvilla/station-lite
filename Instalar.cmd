@echo off
setlocal
cd /d "%~dp0"
if exist "Integrado\StationLite.exe" cd Integrado
set "dest=%LOCALAPPDATA%\StationLite\Integrado"
if not exist "%dest%" mkdir "%dest%"
for %%F in (StationLite.exe WebView2Loader.dll Microsoft.Web.WebView2.Core.dll Microsoft.Web.WebView2.WinForms.dll) do (
 copy /Y "%%F" "%dest%\%%F" >nul
 if errorlevel 1 goto error
)
if exist LICENSE.txt copy /Y LICENSE.txt "%dest%\LICENSE.txt" >nul
if exist LICENSE-StationLite.txt copy /Y LICENSE-StationLite.txt "%dest%\LICENSE-StationLite.txt" >nul
if exist client.local copy /Y client.local "%dest%\client.local" >nul
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $w=New-Object -ComObject WScript.Shell; $s=$w.CreateShortcut([IO.Path]::Combine([Environment]::GetFolderPath('Programs'),'Station Lite.lnk')); $s.TargetPath=[IO.Path]::Combine($env:dest,'StationLite.exe'); $s.WorkingDirectory=$env:dest; $s.IconLocation=$s.TargetPath+',0'; $s.Save()"
if errorlevel 1 goto error
echo Station Lite instalado. Abre Station Lite desde Inicio.
exit /b 0
:error
echo Cierra Station Lite y vuelve a intentar.
pause
exit /b 1
