# Station Lite

![Windows x64](https://img.shields.io/badge/Windows-x64-0078D4)
[![Windows CI](https://github.com/ehernandezvilla/station-lite/actions/workflows/windows.yml/badge.svg?branch=main)](https://github.com/ehernandezvilla/station-lite/actions/workflows/windows.yml)
[![Release](https://img.shields.io/github/v/release/ehernandezvilla/station-lite?include_prereleases)](https://github.com/ehernandezvilla/station-lite/releases)
[![Downloads](https://img.shields.io/github/downloads/ehernandezvilla/station-lite/total)](https://github.com/ehernandezvilla/station-lite/releases)
[![License](https://img.shields.io/github/license/ehernandezvilla/station-lite)](LICENSE)

<p align="center">
  <a href="https://github.com/ehernandezvilla/station-lite/releases">
    <img alt="Descargar / Download Station Lite for Windows x64" height="42" src="https://img.shields.io/badge/%E2%86%93%20Descargar%20%2F%20Download-Windows%20x64-94F9C3?style=for-the-badge&amp;labelColor=19272A">
  </a>
  <br>
  <code>…-Setup.exe</code> · <code>…-win-x64.zip</code> (portable)
</p>

[Español](#español) · [English](#english) · [Rendimiento / Performance](docs/benchmark/README.md) · [Historial / Changelog](changelog.md)

<p align="center">
  <img src="docs/aurora.png" alt="Station Lite · Aurora" width="48%" align="middle">
  <img src="docs/winamp.png" alt="Station Lite · Winamp" width="48%" align="middle">
</p>

## Español

Station Lite es un reproductor independiente para Windows x64 que usa Spotify Connect. La interfaz nativa en C# ofrece dos diseños, Winamp clásico y Aurora. Puedes consultar la biblioteca sin iniciar el motor de audio. Al reproducir en el PC, la aplicación carga el Web Playback SDK dentro de WebView2.

### Rendimiento

En una prueba de tres minutos con la misma canción, Station Lite sin ondas promedió **307 MiB de memoria privada**. Spotify de escritorio promedió 834 MiB y Chrome con Spotify Web, 1.220 MiB tras excluir los procesos identificados como extensiones. La cifra de Chrome incluye el navegador compartido. No medimos cuánto añade abrir Spotify en un navegador ya en uso. Con las aplicaciones minimizadas, Spotify de escritorio usó menos CPU que Station Lite.

[Ver gráficos, condiciones y resultados por minuto](docs/benchmark/README.md)

### Primer uso

1. Instala .NET Framework 4.8 y [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) si faltan. Para reproducir necesitas Spotify Premium.
2. Cierra Station Lite, incluso en la bandeja. Ejecuta el archivo terminado en `-Setup.exe` y sigue el asistente. Se instala para tu usuario y puedes quitarlo desde **Aplicaciones instaladas** en Windows. Si solo hay un ZIP, extráelo y abre `StationLite.exe`. Para compilar el código fuente, consulta [Build](#build).
3. Registra tu aplicación en [Spotify Dashboard](https://developer.spotify.com/dashboard) con Web API y Web Playback SDK. Configura exactamente `http://127.0.0.1:8787/callback` como URI de redirección. Introduce el **Client ID** público cuando se solicite. Mantén el Client Secret fuera de la aplicación.
4. Pulsa **Conectar** y autoriza Spotify en el navegador. Si usas una aplicación con acceso restringido, comprueba que la cuenta esté autorizada en el Dashboard.
5. Haz doble clic en una canción o lista para escuchar en **Este PC**. Para controlar un teléfono, abre Spotify en él, pulsa **Móvil** y selecciona el equipo con doble clic.

### Controles

- **EN / ES** cambia el idioma de la interfaz y guarda tu preferencia. El botón indica el idioma de destino. El idioma inicial es español.
- Haz clic en **STATION** o **AURORA** en la esquina superior izquierda para alternar entre Winamp clásico y Aurora.
- **Biblioteca** abre un resumen de favoritos y listas. En **Inicio** elige una categoría para ver también artistas seguidos, álbumes, pódcasts, episodios, audiolibros, recientes o la cola. Spotify puede pedirte autorización para leer los artistas que sigues.
- **Buscar** usa el tipo seleccionado junto al campo de texto. **Abrir** explora una lista, un artista, un álbum, un pódcast o un audiolibro. Los capítulos se abren en Spotify. **◀** vuelve y **Más** carga otra página. Algunas listas y títulos dependen del acceso que conceda Spotify.
- **Ondas** se activa con un clic en la portada al reproducir en **Este PC**. Otro clic restaura la portada. El medidor refleja todos los sonidos de la salida predeterminada de Windows. Empieza apagado y se detiene al pausar u ocultar la ventana.
- **Ocultar** mantiene la reproducción en la bandeja. Haz doble clic en el icono para volver o usa el menú contextual para cerrar el motor de audio.
- **Salir cuenta** cierra la sesión local. Antes de cambiar el Client ID, cierra la sesión.

## English

Station Lite is an independent Windows x64 player for Spotify Connect. Its native C# interface includes classic Winamp and Aurora layouts. Browsing your library leaves the audio engine unloaded. Local playback starts the Spotify Web Playback SDK inside WebView2.

### Performance

During a three-minute test with the same track, Station Lite with the visualizer off averaged **307 MiB of private memory**. Spotify Desktop averaged 834 MiB and Chrome running Spotify Web averaged 1,220 MiB after excluding identified extension processes. The Chrome figure includes shared browser processes. We did not measure the extra memory used by opening Spotify in an existing browser session. When minimized, Spotify Desktop used less CPU than Station Lite.

[See charts, test conditions and per-minute results](docs/benchmark/README.md)

### Getting started

1. Install .NET Framework 4.8 and [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) if needed. Playback requires Spotify Premium.
2. Close Station Lite, including the tray icon. Run the file ending in `-Setup.exe` and follow the wizard. It installs for your user account and can be removed from **Installed apps** in Windows. If only a ZIP is available, extract it and open `StationLite.exe`. For source builds, see [Build](#build).
3. Register your app in the [Spotify Dashboard](https://developer.spotify.com/dashboard) with Web API and Web Playback SDK access. Add the exact redirect URI `http://127.0.0.1:8787/callback`. Enter your public **Client ID** when prompted. Keep your Client Secret out of the app.
4. Click **EN** in the header to switch from Spanish to English. Click **Connect** and authorize Spotify in your browser. If your app has restricted access, check that the account is authorized in the Dashboard.
5. Double-click a song or playlist to play on **This PC**. To control a phone, open Spotify on it, click **Phone** and double-click the device.

### Controls

- **EN / ES** switches to the language shown on the button and saves the setting.
- Click **STATION** or **AURORA** in the upper left to switch between classic Winamp and Aurora.
- **Library** opens a summary of liked songs and playlists. Use **Home** to select followed artists, albums, podcasts, episodes, audiobooks, recent tracks or the queue. Spotify may ask for permission to read followed artists.
- **Search** uses the type selected beside the text field. **Open** explores a playlist, artist, album, podcast or audiobook. Chapters open in Spotify. **◀** goes back and **More** loads the next page. Spotify may restrict access to some playlists and titles.
- **Audio levels** are off by default. Click the cover while playing on **This PC** to toggle the display. It responds to all sounds on the default Windows output and stops when playback pauses or the window is hidden.
- **Hide** keeps playback running in the system tray. Double-click the tray icon to restore the window. The tray menu can also release the audio engine.
- **Sign out** ends the local session. Sign out before switching Client IDs.

## Build

Windows x64 · Windows PowerShell 5.1 · .NET Framework 4.8 · curl.exe

```powershell
.\Build.ps1
.\Integrado\StationLite.exe
```

La compilación descarga el SDK de WebView2 desde NuGet y verifica su SHA-256. Para distribuir, usa una compilación limpia y conserva la licencia del SDK.

The build downloads the WebView2 SDK from NuGet and verifies its SHA-256. Distribute a clean build with the SDK license. Never include local configuration or session files.

Para crear el instalador desde una compilación existente, ejecuta el siguiente comando con la versión correspondiente. El script descarga Inno Setup 6.7.3, comprueba su SHA-256 y genera el instalador en `lab-webview/dist`.

To package an existing build, run the following command with the appropriate version. It downloads Inno Setup 6.7.3, verifies SHA-256 and writes the installer to `lab-webview/dist`.

```powershell
.\Build-Installer.ps1 -Version v0.2.0
```

### GitHub Actions

Cada push y pull request compila en Windows, prueba ambos diseños desde el ZIP extraído y verifica el SHA-256 en Linux. El paquete queda disponible durante siete días en [Actions](https://github.com/ehernandezvilla/station-lite/actions/workflows/windows.yml). Usa **Run workflow** para probar sin publicar.

Every push and pull request builds on Windows, tests both layouts from the extracted ZIP and verifies SHA-256 on Linux. The package is available for seven days in [Actions](https://github.com/ehernandezvilla/station-lite/actions/workflows/windows.yml). Use **Run workflow** to test without publishing.

| Tag enviado / Pushed tag | Publicación / Publication |
| --- | --- |
| `v0.2.0-beta.1` | Versión preliminar / Pre-release |
| `v0.2.0` | Versión estable / Stable release |

Solo el envío de un tag de versión publica el instalador, el ZIP y sus archivos `.sha256`. Usa un tag nuevo para cada versión.

Only pushing a version tag publishes the installer, ZIP and their `.sha256` files. Use a new tag for each release.

### Pruebas / Tests

```powershell
foreach ($skin in @('--test', '--test aurora')) {
    $p = Start-Process .\Integrado\StationLite.exe -ArgumentList $skin -Wait -PassThru
    if ($p.ExitCode) { throw "Test failed ($skin)" }
}
```

Las pruebas usan datos simulados. Con la aplicación cerrada y una sesión autorizada, `Integrado\Medir.exe` mide CPU y memoria en reposo y comprueba el registro del dispositivo.

Tests use simulated data. With the app closed and an authorized session, `Integrado\Medir.exe` measures idle CPU and memory and checks device registration. It does not test audible playback.

### Datos locales / Local data

La sesión se protege con DPAPI para el usuario de Windows. La versión portátil y la instalada comparten preferencias en `%LOCALAPPDATA%\StationLite`. Los puertos locales 8787 y 18788 se usan para autorización y reproducción.

Session data is protected with Windows DPAPI. Portable and installed copies share preferences in `%LOCALAPPDATA%\StationLite`. Loopback ports 8787 and 18788 are used for authorization and playback.

Station Lite is an independent project and is not affiliated with Spotify.

## Participa / Contribute

[Guía para colaborar / Contribution guidelines](CONTRIBUTING.md)

[Reportar un error / Report a bug](https://github.com/ehernandezvilla/station-lite/issues/new?template=bug.yml) · [Sugerir una mejora / Request a feature](https://github.com/ehernandezvilla/station-lite/issues/new?template=feature.yml)

## Licencia / License

El código de Station Lite se distribuye bajo la [licencia MIT](LICENSE). Los componentes y servicios de terceros conservan sus propias licencias y condiciones.

Station Lite source code is released under the [MIT License](LICENSE). Third-party components and services remain subject to their own licenses and terms.
