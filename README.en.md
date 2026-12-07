# Mr. Momo — Recommended books by type

[Español](README.md) · [English](README.en.md) · [Bable/Asturianu](README.ast.md)

[![CI](https://github.com/BENDER35/mrmomo-recomendados/actions/workflows/ci.yml/badge.svg)](https://github.com/BENDER35/mrmomo-recomendados/actions/workflows/ci.yml)
[![GitLab CI](https://gitlab.com/BENDER_5000/mrmomo-recomendados/badges/main/pipeline.svg)](https://gitlab.com/BENDER_5000/mrmomo-recomendados/-/pipelines)

A **.NET 10** (C#) command-line tool that downloads the
[mrmomo.es](https://mrmomo.es/catalogo) catalogue, groups books by type and
writes a **recommended selection to CSV**.

It runs on **Windows x64** and **Linux x64**. The published build is
*self-contained*: you do not need to install .NET to run it.

> **Important note.** The Mr. Momo website does not currently publish a section
> or API called “recommended”. This program therefore builds a **deterministic,
> explainable and reproducible selection**: within each book type it sorts by
> the chosen criterion (newest first by default) and takes the first *N*. It is
> not an official publisher recommendation or a sales ranking. You can change
> the rule with `--sort`, `--type-by` and `--per-type`.

---

## Quick start

### Windows 10/11 (x64)

1. Download the ZIP from the *Releases* page.
2. Extract it.
3. Open the `windows-x64/` folder.
4. Double-click `run-windows.bat`, or run:

```bat
MrmomoRecomendados.exe
```

`recomendados_mrmomo.csv` will be created in that folder.

### Linux (x64)

```bash
unzip mrmomo-recomendados-1.0.2.zip
cd mrmomo-recomendados-1.0.2/linux-x64
chmod +x MrmomoRecomendados
./MrmomoRecomendados
```

Or use the launcher:

```bash
./run-linux.sh --per-type 10 --output ~/recommended.csv
```

### From source

Requirements: [.NET SDK 10](https://dotnet.microsoft.com/download) and Git.

```bash
git clone https://github.com/BENDER35/mrmomo-recomendados.git
cd mrmomo-recomendados
dotnet test -c Release
dotnet run --project src/MrmomoRecomendados -c Release -- --verbose
```

---

## CSV output

Default file: `recomendados_mrmomo.csv`.

| Column | Content |
| --- | --- |
| `tipo` | Book type: collection, classification or year, depending on `--type-by` |
| `posicion` | Position within that type (1 = first) |
| `titulo` | Book title |
| `autores` | Authors separated by `; ` |
| `anio` | Catalogue year |
| `coleccion` | Publisher collection (Abrazos, Adamantium, etc.) |
| `clasificacion` | Catalogue subject classification |
| `paginas` | Page count, when available |
| `isbn` | ISBN |
| `url` | Book page on mrmomo.es |
| `portada` | Cover image URL |

The file is written as **UTF-8 with BOM** and **CRLF** line endings so that
Excel on Windows displays Spanish accents and columns correctly.

Sample file: [`docs/ejemplo-recomendados.csv`](docs/ejemplo-recomendados.csv).

---

## How the recommendations are chosen

By default:

- **Type** = publisher collection (`--type-by collection`).
- **Selection** = the **5 newest books** in each collection
  (`--per-type 5`, `--sort recent`).
- Ties are broken by page count and then by title.
- Books without a collection are grouped as `Sin colección` (“No collection”).
  Use `--only-collected` to skip them.

The rule is transparent: it uses no cookies, browsing history, votes or personal
data. Change it from the command line whenever you need a different criterion:

```bash
# 10 recommendations per subject classification
MrmomoRecomendados --type-by classification --per-type 10

# Every book, grouped by year
MrmomoRecomendados --type-by year --all

# Alphabetical order within each collection
MrmomoRecomendados --sort title

# Only books that belong to a collection
MrmomoRecomendados --only-collected
```

---

## Options

```text
-o, --output <path>        Output CSV file
                           (default: recomendados_mrmomo.csv)
-n, --per-type <number>    Recommendations per type (default: 5)
    --all                  Include every book in each type
-t, --type-by <mode>       collection | classification | year
                           (default: collection)
-s, --sort <mode>          recent | title | pages
                           (default: recent)
    --include-uncollected  Include books without a collection (default)
    --only-collected       Skip books without a collection
    --url <url>            Catalogue URL
                           (default: https://mrmomo.es/catalogo)
    --fixture <path>       Use a local HTML file instead of downloading
    --timeout <seconds>    HTTP timeout (default: 30)
    --retries <number>     Download retries (default: 3)
-v, --verbose              Show detailed information
    --version              Show version
-h, --help                 Show help
```

Exit codes: `0` success, `1` download or data error, `2` invalid options,
`130` cancelled with `Ctrl+C`.

---

## How it works

1. Downloads `https://mrmomo.es/catalogo` with `HttpClient`, an identifiable
   *User-Agent*, a timeout and retries.
2. The site is a **Next.js (App Router)** application. Catalogue data is
   embedded in the HTML inside Flight protocol calls:
   `self.__next_f.push([1,"..."])`.
3. The program unescapes those strings, finds the `"books"` JSON array and
   parses it with `System.Text.Json`. Bracket matching is string-aware, so
   titles containing brackets, commas or quotes work correctly.
4. Deduplicates by ISBN (or by *slug* when there is no ISBN).
5. Groups, sorts and selects according to the options.
6. Writes the CSV and prints a summary.

The application uses no external NuGet packages: only the .NET base class
library.

---

## Project layout

```text
.
├── src/MrmomoRecomendados/          .NET console application
│   ├── Program.cs                   CLI, download and summary
│   ├── CatalogParser.cs             Next.js HTML parser
│   ├── RecommendationService.cs     Grouping, sorting and selection
│   ├── CsvExporter.cs               UTF-8 BOM + CRLF CSV writer
│   └── Book.cs                      Data model
├── tests/MrmomoRecomendados.Tests/  xUnit tests (26 tests)
├── docs/                            Didactic guides and sample CSV
├── scripts/build-release.sh         Builds the release ZIP, .deb and .exe
├── .github/workflows/ci.yml         Ubuntu + Windows CI
├── .github/workflows/mirror.yml     GitHub → GitLab mirror
└── .gitlab-ci.yml                   GitLab → GitHub mirror
```

---

## Build and publish

```bash
# Tests
dotnet test -c Release

# Self-contained Linux x64 executable
dotnet publish src/MrmomoRecomendados/MrmomoRecomendados.csproj \
  -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -o dist/linux-x64

# Self-contained Windows x64 executable
dotnet publish src/MrmomoRecomendados/MrmomoRecomendados.csproj \
  -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -o dist/win-x64

# Release ZIP with binaries, docs and SHA-256 checksums
./scripts/build-release.sh 1.0.2
```

Both executables have been tested against the same live catalogue and produce
an identical CSV (same MD5/SHA-256 hash).

---

## Verification performed

- `dotnet test`: **26 tests passed**.
- Live run on **Linux x64** with the published binary: 1,102 books read,
  11 types, 33 rows with `--per-type 3`.
- Live run on **Windows x64** with the published `.exe` (under Wine and on
  GitHub Actions `windows-latest`): same result and identical CSV.
- Matrix CI on GitHub Actions for Ubuntu and Windows.
- Bidirectional GitHub ↔ GitLab mirror verified with test commits in both
  directions.

Full details: [`docs/VERIFICACION.md`](docs/VERIFICACION.md).

---

## Repository mirror

- **GitHub (canonical):** <https://github.com/BENDER35/mrmomo-recomendados>
- **GitLab (mirror):** <https://gitlab.com/BENDER_5000/mrmomo-recomendados>

The mirror is automatic and bidirectional:

- A push to `main` on GitHub runs `.github/workflows/mirror.yml`, which pushes
  the same commit to GitLab.
- A push to `main` on GitLab runs `.gitlab-ci.yml`, which pushes the same commit
  to GitHub.
- The GitLab pipeline schedule (every 5 minutes) acts as a safety heartbeat: it
  compares both platforms and fast-forwards any commit that exists only on
  GitHub.
- Because the same SHA travels in both directions, the second push does not
  change the ref and no loop occurs.

Configuration and verification details are in
[`docs/MIRROR.md`](docs/MIRROR.md).

---

## Responsible use and limitations

- The program makes **one HTTP request** to the catalogue (plus retries only on
  failure). It does not crawl individual book pages or download images.
- It respects `robots.txt`: `/catalogo` is allowed.
- Data belongs to its respective owners. This is a technical and educational
  project **not affiliated** with Mr. Momo. Cite the source when reusing the
  data.
- The website structure may change. If the parser stops finding books, open an
  issue with the response HTML or run with `--verbose`.
- The recommendations are an algorithmic selection, not a literary judgement
  or a sales ranking.

---

## Didactic guide

Web version: <https://bender35.github.io/mrmomo-recomendados/>

- [Guía didáctica en español](docs/guia-didactica.es.md)
- [Didactic guide in English](docs/didactic-guide.en.md)
- [Guía didáctica n'Asturianu](docs/guia-didactica.ast.md)

---

## License

MIT. See [`LICENSE`](LICENSE).
