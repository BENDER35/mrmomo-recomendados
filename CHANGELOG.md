# Changelog

Todas las versiones relevantes de este proyecto.

## [1.0.2] — 2026-12-07

### Añadido

- Logotipo de Mr. Momo, favicon y tarjeta social en la web de guías.
- Artefactos de release en tres formatos: ZIP con binarios y documentación,
  paquete `.deb` para Debian/Ubuntu y `.exe` autocontenido para Windows x64.
- Archivo `SHA256SUMS` con las sumas de los tres artefactos publicados.

### Cambiado

- La versión mostrada por `--version` ahora coincide con la versión del
  proyecto.

## [1.0.1] — 2026-12-04

### Añadido

- Página de GitHub Pages con las guías didácticas en español, inglés y bable.
- Reconciliación bidireccional en el *pipeline schedule* de GitLab: recupera
  por *fast-forward* los commits que solo estén en GitHub y los replica de
  vuelta.

### Cambiado

- El espejo ya no depende del cron de GitHub Actions, que no se ejecutó en la
  ventana de verificación. El latido de GitLab cada 5 minutos cubre las dos
  direcciones.
- Nueva variable `GITLAB_PUSH_TOKEN` para el empuje interno de recuperación.
- Correcciones menores de documentación y erratas.

## [1.0.0] — 2026-12-04

### Añadido

- Aplicación de consola .NET 10 para Windows x64 y Linux x64.
- Descarga y parseo del catálogo de mrmomo.es desde el HTML de Next.js.
- Agrupación por colección, clasificación o año.
- Selección configurable de recomendados por tipo (`--per-type`, `--sort`).
- Exportación CSV en UTF-8 con BOM y CRLF.
- 26 pruebas automatizadas con xUnit.
- CI matricial en GitHub Actions (Ubuntu y Windows).
- Espejo automático bidireccional GitHub ↔ GitLab.
- README en español, inglés y bable.
- Guía didáctica en español, inglés y bable.
- ZIP de release con binarios, documentación, CSV de ejemplo y sumas SHA-256.
