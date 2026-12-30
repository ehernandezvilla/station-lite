# Historial de cambios de Station Lite

## [v0.2.1](https://github.com/ehernandezvilla/station-lite/releases/tag/v0.2.1) · 30 de diciembre de 2026

**Instalador para Windows x64.** Esta versión conserva el código del reproductor de v0.2.0 y mejora la distribución.

- Se añadió un asistente de instalación en español e inglés, con acceso en Inicio, acceso opcional en el escritorio y desinstalación desde Windows. Las actualizaciones conservan la configuración del usuario.
- Se amplió el flujo de publicación para generar el instalador `.exe` y el ZIP portátil con sus respectivos archivos SHA-256.
- Se documentó la [comparación de rendimiento](docs/benchmark/README.md) con Spotify Desktop y Spotify Web, incluido el desglose de los procesos de Chrome.
- Se añadieron formularios para reportar errores y sugerir mejoras, un botón de descarga y una imagen para compartir el proyecto.

[Cambios desde v0.2.0](https://github.com/ehernandezvilla/station-lite/compare/v0.2.0...v0.2.1) · [Commit `7e72472`](https://github.com/ehernandezvilla/station-lite/commit/7e72472)

## [v0.2.0](https://github.com/ehernandezvilla/station-lite/tree/v0.2.0) · 30 de diciembre de 2026

**Compilación y pruebas automáticas.** Este tag marca la incorporación de GitHub Actions.

- Se configuraron la compilación en Windows, las pruebas de ambos diseños desde el ZIP extraído y la verificación del SHA-256 en Linux.
- Se automatizó la preparación de versiones estables y preliminares mediante tags. Se corrigieron los saltos de línea de los archivos de verificación para que funcionaran en Linux.

[Cambios desde la beta](https://github.com/ehernandezvilla/station-lite/compare/v0.1.0-beta.1...v0.2.0) · [Commit `2ae017c`](https://github.com/ehernandezvilla/station-lite/commit/2ae017c)

## [v0.1.0-beta.1](https://github.com/ehernandezvilla/station-lite/releases/tag/v0.1.0-beta.1) · 30 de diciembre de 2026

**Primera beta pública.** Reproductor para Windows x64 con Spotify Connect, reproducción local mediante WebView2 y control del móvil.

- Interfaz en español e inglés con diseños Winamp clásico y Aurora, visualizador de audio opcional e indicadores para Mix, Loop y Biblioteca.
- Biblioteca con favoritos, listas, artistas, álbumes, pódcasts, episodios, audiolibros, recientes y cola. Se incorporaron búsqueda por categoría, navegación y carga de más resultados.
- Se corrigió el error de JSON al activar Mix y se habilitó la reproducción continua desde la canción seleccionada.
- Se publicó el código bajo licencia MIT y se distribuyó un ZIP portátil con su SHA-256.

[Commit `64c0dce`](https://github.com/ehernandezvilla/station-lite/commit/64c0dce)
