# Station Lite · Rendimiento / Performance

[Español](#español) · [English](#english) · [CSV](samples.csv) · [Python](measure.py)

![Reproducción con ventana abierta / Playback with the window open](playback.svg)

## Español

Con una canción guardada en la cuenta, Station Lite sin ondas usó **63,2 % menos memoria privada que Spotify Desktop** y **74,8 % menos que Chrome con Spotify Web** en este equipo. Al minimizar los reproductores, Spotify Desktop tuvo el menor consumo medio de CPU. El foco y el tamaño de las ventanas variaron durante la prueba.

### Resultados / Results

Los valores de CPU son porcentajes de la capacidad total de ocho procesadores lógicos. El máximo corresponde a una muestra de aproximadamente un segundo. Los MiB representan memoria privada comprometida. La cantidad de RAM física residente puede ser distinta.

| Estado / State | Aplicación / App | MiB | CPU media / Mean % | CPU máx. / Peak % | Procesos / Processes |
|---|---|---:|---:|---:|---:|
| Biblioteca / Library | Station Lite | 32.2 | 0.003 | 0.19 | 1 |
| Audio listo / Audio ready | Station Lite | 272.6 | 0.033 | 0.77 | 9 |
| Reposo / Idle | Spotify Desktop | 490.3 | 0.442 | 10.93 | 6–7 |
| Reposo / Idle | Chrome (total) | 1,576.7 | 0.753 | 16.99 | 20–34 |
| Reproducción / Playback | Station Lite | 307.3 | 0.538 | 1.96 | 10 |
| Reproducción / Playback | Station Lite + ondas / levels¹ | 313.9 | 0.678 | 1.76 | 10 |
| Reproducción / Playback | Spotify Desktop | 834.2 | 0.765 | 18.94 | 7 |
| Reproducción / Playback | Chrome² | 1,220.1 | 1.055 | 6.63 | 13–14 |
| Bandeja / Tray | Station Lite | 314.9 | 0.680 | 1.56 | 10 |
| Minimizado / Minimized | Spotify Desktop | 823.3 | 0.295 | 15.98 | 7 |
| Minimizado / Minimized | Chrome² ³ | 1,255.3 | 2.426 | 30.11 | 13–17 |

1. Las ondas se probaron en una compilación temporal del mismo código que las activa al inicio y cuenta los repintados. Se descartó un intento sin confirmación visual. El contador pasó de 226 a 3.031 repintados. La ventana tuvo el foco durante 19 segundos. En pausa y en la bandeja el programa detiene el medidor.
2. La comparación de reproducción en Chrome excluye procesos con la marca `--extension-process`. El navegador completo promedió 1.638,5 MiB, de los cuales 418,4 MiB correspondían a esos procesos. Se incluyen procesos compartidos del navegador. No se puede aislar todo el trabajo de cada pestaña o extensión. La fila de reposo incluye las extensiones.
3. Chrome minimizado pasó de 13 a 17 procesos en el último bloque. Los primeros 120 s promediaron 1.192,4 MiB y 1,035 % de CPU. Los últimos 60 s promediaron 1.381,0 MiB y 5,209 %. Conservamos los tres bloques para mostrar la variabilidad.

### ¿Cuánto corresponde a Spotify Web?

**Los 1.220,13 MiB corresponden al navegador con Spotify abierto.** En las mismas 180 muestras, Chrome completo promedió 1.638,54 MiB. Excluimos 418,41 MiB de procesos identificados como extensiones.

| Grupo / Group | Procesos / Processes | MiB | CSV |
|---|---:|---:|---|
| Navegador y servicios compartidos / Browser and shared services | 9 | 785.30 | `shared` |
| Renderizado / Renderers | 4–5 | 434.83 | `renderer` |
| **Chrome filtrado / Filtered Chrome** | **13–14** | **1,220.13** | `chrome` |
| Extensiones excluidas / Excluded extensions | 8–15 | 418.41 | `extension` |
| Chrome completo / Full browser | 21–28 | 1,638.54 | `all` |

El grupo de renderizado puede incluir trabajo ajeno a Spotify. Tampoco sabemos qué parte de los servicios compartidos ya estaba en uso. Por eso, **no podemos concluir que la pestaña de Spotify consuma más memoria que Spotify Desktop**. Para estimar el consumo adicional haría falta repetir la prueba con un perfil limpio, sin extensiones, primero con una pestaña vacía y luego con Spotify Web en esa misma pestaña.

### Condiciones

- 30 de diciembre de 2026. Windows 11 Home, compilación 26300, Intel Core i7-11370H, 23,7 GiB de memoria disponible para Windows. Station Lite con código de v0.2.0, diseño clásico, Chrome 159.0.8154.113 y Spotify Desktop 1.314.3042.0 (Microsoft Store).
- Una sesión por escenario, dividida en tres bloques consecutivos de 60 s. En cada reproducción se reinició el mismo favorito y se esperaron unos segundos. Se comprobó la salida local con los niveles de audio de Windows. Se conservaron los ajustes de cada cliente sin verificar la igualdad de bitrate.
- Se midieron los procesos de cada aplicación por separado. Station Lite incluye sus procesos WebView2. Chrome y Spotify Desktop incluyen sus respectivos grupos de procesos. Excel y otras aplicaciones quedaron fuera de la suma, aunque compiten por recursos. El equipo siguió en uso.
- Ventana abierta significa sin minimizar. Spotify Desktop tuvo el foco en 99 de 180 muestras, Station Lite sin ondas y Chrome en ninguna. Los resultados dependen de la caché, el contenido en pantalla, las extensiones y la actividad del sistema.
- La detección de la primera ventana tardó aproximadamente 2,8 s en Station Lite, 6,2 s en Chrome y 6,3 s en Spotify Desktop. Solo hubo una apertura por aplicación, con sondeo lento al enumerar procesos. Estas cifras incluyen el retardo de detección y no permiten comparar la rapidez para comenzar a escuchar.

## English

With the same saved track and the visualizer off, Station Lite averaged **63.2% less private memory than Spotify Desktop** and **74.8% less than Chrome running Spotify Web** on this machine. Spotify Desktop had the lowest average CPU usage when minimized. [Full results](#resultados--results) include both findings.

- The Windows 11 test used an Intel Core i7-11370H with eight logical processors. CPU is normalized across all eight. Peak CPU covers about one second. Private committed memory may differ from resident RAM.
- Each session comprised three consecutive 60-second blocks. Playback restarted from the same track with several seconds of warm-up. Windows audio levels confirmed local playback. Client settings were retained and bitrates were not verified. The apps remained open together and system activity varied.
- Window sizes and focus differed. Desktop had focus for 99 of 180 playback samples. Chrome and Station Lite with levels off were open in the background. Station Lite includes its WebView2 processes. A temporary build enabled the visualizer by default and counted repaints for the levels test.
- Chrome playback excludes identified extension processes, which averaged 418.4 MiB of 1,638.5 MiB total. Shared browser overhead remains included. Chrome idle includes extensions. During minimized playback the filtered process count rose from 13 to 17. The first two minutes averaged 1,192.4 MiB and 1.035% CPU, the final minute 1,381.0 MiB and 5.209% CPU.
- A single launch per client yielded approximate window detection times of 2.8 s, 6.2 s and 6.3 s for Station Lite, Chrome and Desktop respectively. Slow process polling limits their accuracy. Playback readiness was not timed.

### How much memory did Spotify Web add?

The [Chrome breakdown](#cuánto-corresponde-a-spotify-web) shows 785.30 MiB for browser and shared services plus 434.83 MiB for renderers. We could not attribute all renderer activity to Spotify. **These results do not establish whether the Spotify tab alone used more memory than Spotify Desktop.** Measuring incremental usage would require a clean profile with extensions disabled, comparing a blank tab with Spotify Web in the same tab.

### Repetir la prueba / Reproduce the test

En Windows con Python de 64 bits, inicia la reproducción local, espera unos segundos y ejecuta un comando por escenario. Mantén una sola pestaña de Spotify en Chrome. La opción de excluir extensiones requiere `psutil`. Usa un nombre de archivo nuevo para cada ejecución.

On Windows with 64-bit Python, start local playback, allow a short warm-up and run one command per scenario. Keep only Spotify open in Chrome. Filtering extensions requires `psutil`. Use a new output filename for each run.

```powershell
python docs/benchmark/measure.py station station.csv
python docs/benchmark/measure.py desktop desktop.csv
python docs/benchmark/measure.py chrome web.csv --exclude-extensions
```

[CSV](samples.csv) · `chrome-first` = primera medición sin filtro / initial unfiltered run. `chrome`, `extension` y / and `all` = navegador filtrado, extensiones y total en la repetición / filtered browser, extensions and total in the repeat. Las columnas de audio y ventana corresponden al reproductor completo / Audio and window columns refer to the entire player.

El script solo mide procesos. Verifica la reproducción y el estado de la ventana por separado. La CPU se calcula con los procesos presentes en muestras consecutivas, lo que puede subestimar procesos breves.

The script only measures processes. Verify playback and window state separately. CPU deltas use processes present in consecutive samples, so short-lived processes can be undercounted.
