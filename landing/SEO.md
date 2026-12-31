# SEO de Station Lite

## Auditoría local del 31 de diciembre de 2026

Lighthouse 12.8.2, categoría SEO móvil en Chrome, obtuvo 100/100 en / y /es/. El resultado cubre los controles automáticos de Lighthouse. El sitio aún no estaba publicado. No se midieron posiciones, búsquedas mensuales ni tráfico.

| Ruta | Consulta principal propuesta | Intenciones adicionales |
| --- | --- | --- |
| / | lightweight Spotify player for Windows | Station Lite download, portable Spotify player for Windows, Spotify Connect |
| /es/ | reproductor ligero de Spotify para Windows | descargar Station Lite, reproductor portátil de Spotify, Spotify Connect |

Se eligieron por las funciones reales del producto. Evitar prometer acceso gratuito a Spotify. La descarga de Station Lite es gratuita y la reproducción requiere Premium y Client ID propio.

Ambas páginas tienen título y descripción propios, un H1, canonical, alternativas en inglés y español, x-default en inglés, Open Graph y Twitter Card. La prueba sin JavaScript comprueba los enlaces de idioma, anclas, JSON-LD, descarga del instalador, sitemap, robots y PNG de 1200 × 630. Se comprobó también el cambio de origen con un dominio de prueba. El marcado SoftwareApplication describe el producto sin atribuirle reseñas ni valoraciones. No se verificó la elegibilidad para resultados enriquecidos.

## Repetir desde landing

Con Node 22 y Chrome instalado, ejecutar npm ci, npm run build y npm run preview -- --host 127.0.0.1 --port 4321. En otra terminal ejecutar npm run seo y node check.mjs. Si Chrome está en otra ruta, definir CHROME_PATH. Para regenerar las tarjetas ejecutar npm run cards con la vista previa activa y volver a compilar.

Para repetir Lighthouse en cada ruta, sustituir la URL según corresponda.

    npx lighthouse http://127.0.0.1:4321/ --only-categories=seo --chrome-flags="--headless"

## Publicación

Configurar SITE_URL con el origen HTTPS definitivo en Vercel y volver a compilar. Si se omite, se usa VERCEL_PROJECT_PRODUCTION_URL. Fuera de Vercel el valor de respaldo es local. Las vistas previas de Vercel usan noindex.

Comprobar en producción las redirecciones al dominio canónico, el acceso de rastreadores a las imágenes y el HTML de ambas rutas. Validar el marcado con Rich Results Test y enviar /sitemap.xml a Search Console. Revisar consultas y clics por idioma cuando haya datos. Actualizar version en src/pages/[...lang].astro al cambiar la descarga.
