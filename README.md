# Mr. Momo — Recomendados por tipo de libro

[Español](README.md) · [English](README.en.md) · [Bable/Asturianu](README.ast.md)

[![CI](https://github.com/BENDER35/mrmomo-recomendados/actions/workflows/ci.yml/badge.svg)](https://github.com/BENDER35/mrmomo-recomendados/actions/workflows/ci.yml)
[![GitLab CI](https://gitlab.com/BENDER_5000/mrmomo-recomendados/badges/main/pipeline.svg)](https://gitlab.com/BENDER_5000/mrmomo-recomendados/-/pipelines)

Herramienta de línea de comandos escrita en **.NET 10** (C#) que descarga el
catálogo de [mrmomo.es](https://mrmomo.es/catalogo), agrupa los libros por tipo
y guarda una selección de **recomendados en formato CSV**.

Funciona en **Windows x64** y **Linux x64**. La versión publicada es
*self-contained*: no hace falta instalar .NET para ejecutarla.

> **Una aclaración importante.** La web de Mr. Momo no publica hoy una sección
> ni una API llamada «recomendados». Por eso este programa construye una
> selección **determinista, explicable y reproducible**: dentro de cada tipo de
> libro ordena por el criterio elegido (por defecto, el más reciente primero) y
> toma los primeros *N*. No es una recomendación oficial de la editorial ni un
> ranking de ventas. Puedes cambiar el criterio con `--sort`, `--type-by` y
> `--per-type`.

---

## Inicio rápido

### Windows 10/11 (x64)

1. Descarga el ZIP desde la página de *Releases*.
2. Descomprime el archivo.
3. Entra en `windows-x64/`.
4. Haz doble clic en `run-windows.bat` o ejecuta:

```bat
MrmomoRecomendados.exe
```

Se creará `recomendados_mrmomo.csv` en esa carpeta.

### Linux (x64)

```bash
unzip mrmomo-recomendados-1.0.2.zip
cd mrmomo-recomendados-1.0.2/linux-x64
chmod +x MrmomoRecomendados
./MrmomoRecomendados
```

También puedes usar el lanzador:

```bash
./run-linux.sh --per-type 10 --output ~/recomendados.csv
```

### Desde el código fuente

Requisitos: [.NET SDK 10](https://dotnet.microsoft.com/download) y Git.

```bash
git clone https://github.com/BENDER35/mrmomo-recomendados.git
cd mrmomo-recomendados
dotnet test -c Release
dotnet run --project src/MrmomoRecomendados -c Release -- --verbose
```

---

## Qué genera el CSV

Archivo por defecto: `recomendados_mrmomo.csv`.

| Columna | Contenido |
| --- | --- |
| `tipo` | Tipo de libro: colección, clasificación o año, según `--type-by` |
| `posicion` | Lugar que ocupa dentro de ese tipo (1 = primero) |
| `titulo` | Título del libro |
| `autores` | Autores separados por `; ` |
| `anio` | Año del catálogo |
| `coleccion` | Colección editorial (Abrazos, Adamantium, etc.) |
| `clasificacion` | Clasificación temática del catálogo |
| `paginas` | Número de páginas, si consta |
| `isbn` | ISBN |
| `url` | Ficha del libro en mrmomo.es |
| `portada` | URL de la cubierta |

El archivo se escribe en **UTF-8 con BOM** y saltos de línea **CRLF** para que
Excel en Windows muestre bien los acentos y las columnas.

Ejemplo incluido: [`docs/ejemplo-recomendados.csv`](docs/ejemplo-recomendados.csv).

---

## Cómo se eligen los recomendados

Por defecto:

- **Tipo** = colección editorial (`--type-by collection`).
- **Selección** = los **5 libros más recientes** de cada colección
  (`--per-type 5`, `--sort recent`).
- Los empates se resuelven por número de páginas y después por título.
- Los libros sin colección se agrupan como `Sin colección`. Se pueden omitir
  con `--only-collected`.

La regla es transparente: no usa cookies, historiales, votos ni datos
personales. Si quieres otro criterio, cámbialo desde la línea de comandos:

```bash
# 10 recomendados por clasificación temática
MrmomoRecomendados --type-by classification --per-type 10

# Todos los libros, agrupados por año
MrmomoRecomendados --type-by year --all

# Orden alfabético dentro de cada colección
MrmomoRecomendados --sort title

# Solo libros con colección
MrmomoRecomendados --only-collected
```

---

## Opciones

```text
-o, --output <ruta>        Archivo CSV de salida
                           (por defecto: recomendados_mrmomo.csv)
-n, --per-type <número>    Recomendados por tipo (por defecto: 5)
    --all                  Incluye todos los libros de cada tipo
-t, --type-by <modo>       collection | classification | year
                           (por defecto: collection)
-s, --sort <modo>          recent | title | pages
                           (por defecto: recent)
    --include-uncollected  Incluye libros sin colección (por defecto)
    --only-collected       Omite los libros sin colección
    --url <url>            URL del catálogo
                           (por defecto: https://mrmomo.es/catalogo)
    --fixture <ruta>       Usa un HTML local en vez de descargar la web
    --timeout <segundos>   Tiempo máximo de la petición (por defecto: 30)
    --retries <número>     Reintentos de descarga (por defecto: 3)
-v, --verbose              Muestra información detallada
    --version              Muestra la versión
-h, --help                 Muestra la ayuda
```

Códigos de salida: `0` correcto, `1` error de descarga o de datos, `2` error de
opciones, `130` cancelado con `Ctrl+C`.

---

## Cómo funciona por dentro

1. Descarga `https://mrmomo.es/catalogo` con `HttpClient`, *User-Agent*
   identificable, tiempo máximo y reintentos.
2. La web es una aplicación **Next.js (App Router)**. Los datos del catálogo
   vienen incrustados en el HTML dentro de las llamadas del protocolo Flight:
   `self.__next_f.push([1,"..."])`.
3. El programa desescapa esas cadenas, localiza el array JSON `"books"` y lo
   parsea con `System.Text.Json`. El emparejamiento de corchetes respeta las
   cadenas, así que funciona con títulos que contienen corchetes, comas o
   comillas.
4. Deduplica por ISBN (o por *slug* si no hay ISBN).
5. Agrupa, ordena y selecciona según las opciones.
6. Escribe el CSV y muestra un resumen por consola.

No se necesita ningún paquete NuGet externo en la aplicación: solo la biblioteca
estándar de .NET.

---

## Estructura del proyecto

```text
.
├── src/MrmomoRecomendados/          Aplicación de consola .NET
│   ├── Program.cs                   CLI, descarga y resumen
│   ├── CatalogParser.cs             Parser del HTML de Next.js
│   ├── RecommendationService.cs     Agrupación, orden y selección
│   ├── CsvExporter.cs               CSV UTF-8 con BOM y CRLF
│   └── Book.cs                      Modelo de datos
├── tests/MrmomoRecomendados.Tests/  Pruebas xUnit (26 pruebas)
├── docs/                            Guías didácticas y CSV de ejemplo
├── scripts/build-release.sh         Genera ZIP, .deb y .exe de release
├── .github/workflows/ci.yml         CI en Ubuntu y Windows
├── .github/workflows/mirror.yml     Espejo GitHub → GitLab
└── .gitlab-ci.yml                   Espejo GitLab → GitHub
```

---

## Compilar y publicar

```bash
# Pruebas
dotnet test -c Release

# Ejecutable Linux x64 autocontenido
dotnet publish src/MrmomoRecomendados/MrmomoRecomendados.csproj \
  -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -o dist/linux-x64

# Ejecutable Windows x64 autocontenido
dotnet publish src/MrmomoRecomendados/MrmomoRecomendados.csproj \
  -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -o dist/win-x64

# ZIP de release con binarios, documentación y sumas SHA-256
./scripts/build-release.sh 1.0.2
```

Los dos ejecutables se han probado con el mismo catálogo real y generan un CSV
idéntico (mismo hash MD5/SHA-256).

---

## Verificación realizada

- `dotnet test`: **26 pruebas superadas**.
- Prueba real en **Linux x64** con el binario publicado: 1.102 libros leídos,
  11 tipos, 33 filas con `--per-type 3`.
- Prueba real en **Windows x64** con el `.exe` publicado (ejecutado bajo Wine y
  en GitHub Actions `windows-latest`): mismo resultado y CSV idéntico.
- CI matricial en GitHub Actions para Ubuntu y Windows.
- Espejo bidireccional GitHub ↔ GitLab verificado con commits de prueba en
  ambos sentidos.

Detalle completo: [`docs/VERIFICACION.md`](docs/VERIFICACION.md).

---

## Espejo del repositorio

- **GitHub (canónico):** <https://github.com/BENDER35/mrmomo-recomendados>
- **GitLab (espejo):** <https://gitlab.com/BENDER_5000/mrmomo-recomendados>

El espejo es automático y bidireccional:

- Un *push* a `main` en GitHub lanza `.github/workflows/mirror.yml`, que empuja
  el mismo commit a GitLab.
- Un *push* a `main` en GitLab lanza `.gitlab-ci.yml`, que empuja el mismo
  commit a GitHub.
- El *pipeline schedule* de GitLab (cada 5 minutos) actúa como latido de
  seguridad: compara ambas plataformas y recupera por *fast-forward* cualquier
  commit que solo esté en GitHub.
- Al viajar el mismo SHA en ambos sentidos, el segundo empuje no cambia la
  referencia y no se produce un bucle.

Los detalles de configuración y verificación están en
[`docs/MIRROR.md`](docs/MIRROR.md).

---

## Uso responsable y límites

- El programa hace **una petición HTTP** al catálogo (con reintentos solo si
  falla). No rastrea fichas individuales ni descarga imágenes.
- Respeta `robots.txt`: la ruta `/catalogo` está permitida.
- Los datos pertenecen a sus titulares. Este proyecto es un ejercicio técnico y
  educativo **no afiliado** a Mr. Momo. Cita la fuente cuando reutilices los
  datos.
- La estructura de la web puede cambiar. Si el parser deja de encontrar libros,
  abre una *issue* con el HTML de respuesta o ejecuta con `--verbose`.
- Las recomendaciones son una selección algorítmica, no una valoración
  literaria ni un ranking de ventas.

---

## Guía didáctica

Versión web: <https://bender35.github.io/mrmomo-recomendados/>

- [Guía didáctica en español](docs/guia-didactica.es.md)
- [Didactic guide in English](docs/didactic-guide.en.md)
- [Guía didáctica n'Asturianu](docs/guia-didactica.ast.md)

---

## Licencia

MIT. Consulta [`LICENSE`](LICENSE).


## Uso en Windows

- **WSL2 (recomendado):** `wsl --install`, después abre Ubuntu y ejecuta los scripts `.sh` como en Linux.
- **PowerShell nativo:** los scripts de espejo tienen versión `.ps1` en `scripts/`:

```powershell
$env:GITLAB_TOKEN = "tu-token-de-gitlab"
.\scripts\mirror-to-gitlab.ps1
$env:GH_TOKEN = "tu-token-de-github"
.\scripts\mirror-to-github.ps1
```

- Si el script principal solo existe en Bash, ejecútalo desde WSL o Git Bash.


## Uso en Android

- **Termux (recomendado):** instala Termux desde F-Droid y ejecuta `pkg update && pkg install git openssh`; después clona el repositorio con `git clone <url>`.
- **Scripts de espejo para Termux:** están en `scripts/` con el sufijo `.termux.sh`:

```bash
export GITLAB_TOKEN="tu-token-de-gitlab"
./scripts/mirror-to-gitlab.termux.sh
export GH_TOKEN="tu-token-de-github"
./scripts/mirror-to-github.termux.sh
```

- Los scripts `.sh` originales también funcionan en Termux. Si alguna herramienta requiere escritorio, usa `proot-distro install ubuntu`.


## Versión Windows (.NET)

El espejo también está implementado en C#/.NET 10 en `dotnet/MirrorNet`:

```powershell
cd dotnet\MirrorNet
dotnet publish -c Release -r win-x64 --self-contained false
$env:GITLAB_TOKEN = "tu-token-de-gitlab"
.\bin\Release\net10.0\win-x64\publish\MirrorNet.exe --to=gitlab
$env:GH_TOKEN = "tu-token-de-github"
.\bin\Release\net10.0\win-x64\publish\MirrorNet.exe --to=github
```

Los repositorios de destino ya vienen configurados en `mirror.json`; también puedes indicarlos con `--repo=owner/name.git`.

<!-- PLATAFORMAS:INICIO -->
## Plataformas: Windows · Android (APK) · Termux y espejo GitHub <-> GitLab

| Plataforma | Versión en este repo | Uso |
|---|---|---|
| Linux | Programa principal del repo (`src/MrmomoRecomendados/MrmomoRecomendados.csproj`) | Ejecuta el programa como indica el README principal |
| Windows | `windows/mrmomo-recomendados.cmd` / `windows/mrmomo-recomendados.ps1`, o el proyecto .NET: `src/MrmomoRecomendados/MrmomoRecomendados.csproj`, `tests/MrmomoRecomendados.Tests/MrmomoRecomendados.Tests.csproj` | `powershell -ExecutionPolicy Bypass -File windows\mrmomo-recomendados.ps1 --list` · `windows\mrmomo-recomendados.cmd` |
| Android (APK) | `android/mrmomo-recomendados.apk` (WebView + puente a Termux) | Instala el APK y pulsa «Ejecutar en Termux» (requiere Termux de F-Droid) |
| Termux | `termux/mrmomo-recomendados.sh` | `bash termux/mrmomo-recomendados.sh --install` · `bash termux/mrmomo-recomendados.sh --list` · `bash termux/mrmomo-recomendados.sh --run 1` |

- **Espejo bidireccional automático:** GitHub: https://github.com/BENDER35/mrmomo-recomendados · GitLab: https://gitlab.com/BENDER_5000/mrmomo-recomendados
- GitLab → GitHub: *push mirror* nativo de GitLab (Settings → Repository → Mirroring) + respaldo `mirror-pull-gitlab.yml`.
- GitHub → GitLab: workflow `mirror-to-gitlab.yml` + `scripts/mirror.sh --to gitlab` (sin `--force`; si diverge, avisa).
- Verificar sin escribir: `bash scripts/mirror.sh --to gitlab --verify` y `bash scripts/mirror.sh --to github --verify`.
- Detalle completo y comandos de compilación: [`PLATAFORMAS.md`](PLATAFORMAS.md).
<!-- PLATAFORMAS:FIN -->
