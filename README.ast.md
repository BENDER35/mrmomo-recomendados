# Mr. Momo — Recomendaos por tipu de llibru

[Español](README.md) · [English](README.en.md) · [Bable/Asturianu](README.ast.md)

[![CI](https://github.com/BENDER35/mrmomo-recomendados/actions/workflows/ci.yml/badge.svg)](https://github.com/BENDER35/mrmomo-recomendados/actions/workflows/ci.yml)
[![GitLab CI](https://gitlab.com/BENDER_5000/mrmomo-recomendados/badges/main/pipeline.svg)](https://gitlab.com/BENDER_5000/mrmomo-recomendados/-/pipelines)

Ferramienta de llinia de comandos escrita en **.NET 10** (C#) que descarga'l
catálogu de [mrmomo.es](https://mrmomo.es/catalogo), arrexunta los llibros por
tipu y guarda una seleición de **recomendaos en formatu CSV**.

Funciona en **Windows x64** y **Linux x64**. La versión publicada ye
*autónoma*: nun fai falta instalar .NET pa executala.

> **Una aclaración importante.** La web de Mr. Momo nun publica anguaño una
> seición nin una API llamada «recomendaos». Por eso esti programa constrúi una
> seleición **determinista, esplicable y reproducible**: dientro de cada tipu de
> llibru ordena pol criteriu escoyíu (por defeutu, el más reciente primero) y
> toma los primeros *N*. Nun ye una recomendación oficial de la editorial nin un
> ranking de ventes. Puedes cambiar el criteriu con `--sort`, `--type-by` y
> `--per-type`.

---

## Entamu rápidu

### Windows 10/11 (x64)

1. Descarga'l ZIP dende la páxina de *Releases*.
2. Descomprime'l ficheru.
3. Entra en `windows-x64/`.
4. Fai doble clic en `run-windows.bat` o executa:

```bat
MrmomoRecomendados.exe
```

Crearáse `recomendados_mrmomo.csv` nesa carpeta.

### Linux (x64)

```bash
unzip mrmomo-recomendados-1.0.2.zip
cd mrmomo-recomendados-1.0.2/linux-x64
chmod +x MrmomoRecomendados
./MrmomoRecomendados
```

Tamién puedes usar el llanzador:

```bash
./run-linux.sh --per-type 10 --output ~/recomendaos.csv
```

### Dende'l códigu fonte

Requisitos: [.NET SDK 10](https://dotnet.microsoft.com/download) y Git.

```bash
git clone https://github.com/BENDER35/mrmomo-recomendados.git
cd mrmomo-recomendados
dotnet test -c Release
dotnet run --project src/MrmomoRecomendados -c Release -- --verbose
```

---

## Qué xenera'l CSV

Ficheru por defeutu: `recomendados_mrmomo.csv`.

| Columna | Conteníu |
| --- | --- |
| `tipo` | Tipu de llibru: coleición, clasificación o añu, según `--type-by` |
| `posicion` | Llugar que ocupa dientro d'esi tipu (1 = primeru) |
| `titulo` | Títulu del llibru |
| `autores` | Autores separtaos por `; ` |
| `anio` | Añu del catálogu |
| `coleccion` | Coleición editorial (Abrazos, Adamantium, etc.) |
| `clasificacion` | Clasificación temática del catálogu |
| `paginas` | Númberu de páxines, si consta |
| `isbn` | ISBN |
| `url` | Ficha del llibru en mrmomo.es |
| `portada` | URL de la cubierta |

El ficheru escribise en **UTF-8 con BOM** y saltos de llinia **CRLF** pa que
Excel en Windows amuese bien los acentos y les columnes.

Exemplu incluyíu: [`docs/ejemplo-recomendados.csv`](docs/ejemplo-recomendados.csv).

---

## Cómo s'escueyen los recomendaos

Por defeutu:

- **Tipu** = coleición editorial (`--type-by collection`).
- **Seleición** = los **5 llibros más recientes** de cada coleición
  (`--per-type 5`, `--sort recent`).
- Los empates resuélvense pol númberu de páxines y dempués pol títulu.
- Los llibros ensin coleición arrexúntense como `Sin colección`. Pueden omitise
  con `--only-collected`.

La regla ye tresparente: nun usa cookies, historiales, votos nin datos
personales. Si quies otru criteriu, cámbialu dende la llinia de comandos:

```bash
# 10 recomendaos por clasificación temática
MrmomoRecomendados --type-by classification --per-type 10

# Tolos llibros, arrexuntaos por añu
MrmomoRecomendados --type-by year --all

# Orde alfabéticu dientro de cada coleición
MrmomoRecomendados --sort title

# Solo llibros con coleición
MrmomoRecomendados --only-collected
```

---

## Opciones

```text
-o, --output <ruta>        Ficheru CSV de salida
                           (por defeutu: recomendados_mrmomo.csv)
-n, --per-type <númberu>   Recomendaos por tipu (por defeutu: 5)
    --all                  Inclúi tolos llibros de cada tipu
-t, --type-by <modu>       collection | classification | year
                           (por defeutu: collection)
-s, --sort <modu>          recent | title | pages
                           (por defeutu: recent)
    --include-uncollected  Inclúi llibros ensin coleición (por defeutu)
    --only-collected       Omite los llibros ensin coleición
    --url <url>            URL del catálogu
                           (por defeutu: https://mrmomo.es/catalogo)
    --fixture <ruta>       Usa un HTML llocal en vez de descargar la web
    --timeout <segundos>   Tiempu máximu de la petición (por defeutu: 30)
    --retries <númberu>    Reintentos de descarga (por defeutu: 3)
-v, --verbose              Amuesa información detallada
    --version              Amuesa la versión
-h, --help                 Amuesa l'ayuda
```

Códigos de salida: `0` correcto, `1` error de descarga o de datos, `2` error
d'opciones, `130` canceláu con `Ctrl+C`.

---

## Cómo funciona per dientro

1. Descarga `https://mrmomo.es/catalogo` con `HttpClient`, *User-Agent*
   identificable, tiempu máximu y reintentos.
2. La web ye una aplicación **Next.js (App Router)**. Los datos del catálogu
   vienen incrustaos nel HTML dientro de les llamaes del protocolu Flight:
   `self.__next_f.push([1,"..."])`.
3. El programa desescapa eses cadenes, alcuentra l'array JSON `"books"` y
   analízalu con `System.Text.Json`. L'empareyamientu de corchetes respeta les
   cadenes, asina que funciona con títulos que tienen corchetes, comes o
   comines.
4. Deduplica por ISBN (o por *slug* si nun hai ISBN).
5. Arrexunta, ordena y escueye según les opciones.
6. Escribe'l CSV y amuesa un resume per consola.

La aplicación nun necesita nengún paquete NuGet esternu: solo la biblioteca
estándar de .NET.

---

## Estructura del proyeutu

```text
.
├── src/MrmomoRecomendados/          Aplicación de consola .NET
│   ├── Program.cs                   CLI, descarga y resume
│   ├── CatalogParser.cs             Parser del HTML de Next.js
│   ├── RecommendationService.cs     Agrupación, orde y seleición
│   ├── CsvExporter.cs               CSV UTF-8 con BOM y CRLF
│   └── Book.cs                      Modelu de datos
├── tests/MrmomoRecomendados.Tests/  Pruebes xUnit (26 pruebes)
├── docs/                            Guíes didáutiques y CSV d'exemplu
├── scripts/build-release.sh         Xenera ZIP, .deb y .exe de release
├── .github/workflows/ci.yml         CI n'Ubuntu y Windows
├── .github/workflows/mirror.yml     Espeyu GitHub → GitLab
└── .gitlab-ci.yml                   Espeyu GitLab → GitHub
```

---

## Compilar y publicar

```bash
# Pruebes
dotnet test -c Release

# Executable Linux x64 autónomu
dotnet publish src/MrmomoRecomendados/MrmomoRecomendados.csproj \
  -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -o dist/linux-x64

# Executable Windows x64 autónomu
dotnet publish src/MrmomoRecomendados/MrmomoRecomendados.csproj \
  -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -o dist/win-x64

# ZIP de release con binarios, documentación y sumes SHA-256
./scripts/build-release.sh 1.0.2
```

Los dos executables probáronse col mesmu catálogu real y xeneren un CSV
idénticu (mesmu hash MD5/SHA-256).

---

## Verificación fecha

- `dotnet test`: **26 pruebes superaes**.
- Prueba real en **Linux x64** col binariu publicáu: 1.102 llibros lleíos,
  11 tipos, 33 fileres con `--per-type 3`.
- Prueba real en **Windows x64** col `.exe` publicáu (executáu con Wine y en
  GitHub Actions `windows-latest`): mesmu resultáu y CSV idénticu.
- CI matricial en GitHub Actions pa Ubuntu y Windows.
- Espeyu bidireccional GitHub ↔ GitLab verificáu con commits de prueba nos dos
  sentíos.

Detalle completu: [`docs/VERIFICACION.md`](docs/VERIFICACION.md).

---

## Espeyu del repositoriu

- **GitHub (canónicu):** <https://github.com/BENDER35/mrmomo-recomendados>
- **GitLab (espeyu):** <https://gitlab.com/BENDER_5000/mrmomo-recomendados>

L'espeyu ye automáticu y bidireccional:

- Un *push* a `main` en GitHub llanza `.github/workflows/mirror.yml`, qu'emburria
  el mesmu commit a GitLab.
- Un *push* a `main` en GitLab llanza `.gitlab-ci.yml`, qu'emburria el mesmu
  commit a GitHub.
- El *pipeline schedule* de GitLab (cada 5 minutos) fai de llatíu de seguridá:
  compara les dos plataformes y recupera por *fast-forward* cualquier commit que
  solo tea en GitHub.
- Como'l mesmu SHA viaxa nos dos sentíos, el segundu emburrie nun camuda la
  referencia y nun se produz un bucle.

Los detalles de configuración y verificación tán en
[`docs/MIRROR.md`](docs/MIRROR.md).

---

## Uso responsable y llímites

- El programa fai **una petición HTTP** al catálogu (con reintentos solo si
  falla). Nun rastrexea fiches individuales nin descarga imáxenes.
- Respeta `robots.txt`: la ruta `/catalogo` ta permitida.
- Los datos pertenecen a los sos titulares. Esti proyeutu ye un exerciciu
  téunicu y educativu **non afiliáu** a Mr. Momo. Cita la fonte cuando
  reutilices los datos.
- La estructura de la web pue cambiar. Si'l parser dexa d'alcontrar llibros,
  abre una *issue* col HTML de respuesta o executa con `--verbose`.
- Los recomendaos son una seleición algorítmica, non una valoración lliteraria
  nin un ranking de ventes.

---

## Guía didáctica

Versión web: <https://bender35.github.io/mrmomo-recomendados/>

- [Guía didáctica en español](docs/guia-didactica.es.md)
- [Didactic guide in English](docs/didactic-guide.en.md)
- [Guía didáctica n'Asturianu](docs/guia-didactica.ast.md)

---

## Llicencia

MIT. Consulta [`LICENSE`](LICENSE).
