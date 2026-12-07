# Verificación de funcionamiento y del espejo

Fecha de la verificación: **2026-12-04** (versión 1.0.1) y **2026-12-07**
(versión 1.0.2).

Este documento recoge las pruebas realizadas antes de publicar las versiones
`1.0.1` y `1.0.2`. No contiene tokens ni credenciales.

---

## 1. Entorno local

| Elemento | Valor |
| --- | --- |
| Sistema | Ubuntu 26.04 LTS (x86-64) |
| SDK .NET | 10.0.115 |
| Wine | 11.23 (para probar el `.exe` de Windows en Linux) |
| Git | 2.53.0 |
| GitHub CLI | 2.46.0 |
| GitLab CLI | 1.53.0 |

---

## 2. Pruebas automatizadas

```bash
dotnet test -c Release
```

Resultado:

```text
Correctas! - Con error: 0, Superado: 26, Omitido: 0, Total: 26
```

Cobertura funcional de las pruebas:

- parseo del HTML de Next.js y del protocolo Flight;
- corchetes, comas y comillas dentro de títulos;
- deduplicación por ISBN;
- agrupación por colección, clasificación y año;
- orden por reciente, título y páginas;
- escape de CSV;
- UTF-8 con BOM;
- opciones de línea de comandos y errores de validación.

---

## 3. Prueba real en Linux x64

Binario publicado como *self-contained single file*:

```bash
./MrmomoRecomendados --output recomendados.csv --per-type 3 --verbose
```

Resultado:

```text
Libros encontrados: 1.102
Tipos de libro: 11 (agrupados por colección)
Recomendados por tipo: 3
Filas escritas: 33
```

Archivo comprobado con `csv.DictReader` de Python: 33 filas, cabecera correcta,
acentos correctos.

---

## 4. Prueba real en Windows x64

El `.exe` publicado se ejecutó de dos formas:

1. En local con **Wine 11.23**, sobre el ZIP de release extraído.
2. En **GitHub Actions `windows-latest`**, dentro del workflow de CI.

Resultado con `--per-type 2`:

```text
Libros encontrados: 1.102
Tipos de libro: 11 (agrupados por colección)
Recomendados por tipo: 2
Filas escritas: 22
```

El CSV de Windows y el de Linux fueron **idénticos**:

```text
cmp release_win.csv release_linux.csv
# salida: 0 (sin diferencias)
```

En la prueba con `--per-type 3`, ambos archivos tuvieron el mismo MD5:

```text
d8d39ddc59a88c7be907aabfb2fad0db
```

---

## 5. Integración continua

Workflow `CI` de GitHub Actions. La ejecución **47243276001** (commit `28a37a8`,
disparada automáticamente por un `push`) pasó en las dos plataformas:

| Job | Resultado |
| --- | --- |
| `Test (ubuntu-latest)` | correcto |
| `Test (windows-latest)` | correcto |

Cada job ejecuta `dotnet restore`, `dotnet build`, `dotnet test` y una prueba
real de descarga con `--per-type 3`, y publica el CSV como artefacto.

Los workflows usan versiones recientes de las acciones:
`actions/checkout@v7`, `actions/setup-dotnet@v6` y `actions/upload-artifact@v7`.

---

## 6. Espejo GitHub ↔ GitLab

### 6.1 Estado inicial

Commit inicial `3ff63a5` presente en las dos plataformas.

### 6.2 GitHub → GitLab

- Workflow manual `Mirror to GitLab`: ejecución **47241486691**, correcta.
- GitLab `main` actualizado al mismo SHA `3ff63a5`.

### 6.3 GitLab → GitHub

- Commit creado directamente en GitLab:
  `4df593b docs: registrar verificacion del espejo GitLab -> GitHub`.
- Pipeline de GitLab **3151404426**, correcta.
- GitHub `main` actualizado al mismo SHA `4df593b`.
- No se generaron ejecuciones nuevas en GitHub por el empuje de vuelta, lo que
  confirma que no hay bucle.

### 6.4 GitHub → GitLab

- Commit `30ddf01` empujado desde GitHub.
- Workflow `Mirror to GitLab`: ejecución automática por evento `push`
  **47242809342**, correcta.
- GitLab `main` actualizado al mismo SHA `30ddf01`.
- Pipeline de GitLab asociada: **3151418528**, correcta.

Durante la ventana de verificación, GitHub Actions declaró una incidencia
parcial (`Partially Degraded Service`) y retrasó algunos eventos. Por eso se
añadió el latido bidireccional descrito en 6.6. Una vez que GitHub procesó la
cola, el `push` de `30ddf01` disparó el workflow sin intervención manual y el
espejo quedó sincronizado.

### 6.5 Comprobación final

```bash
gh api repos/BENDER35/mrmomo-recomendados/commits/main --jq .sha
glab api projects/89848641/repository/commits/main \
  | python3 -c 'import json,sys; print(json.load(sys.stdin)["id"])'
```

Los dos comandos devuelven el mismo SHA.

### 6.6 Latido programado (v1.0.1)

GitHub no ejecutó el `schedule` de `mirror.yml` en la ventana de verificación.
Para no depender de él, en la versión `1.0.1` el *pipeline schedule* de GitLab
(**4601807**, cada 5 minutos sobre `main`) pasó a ser un latido bidireccional:

1. Trae `main` y las etiquetas de GitHub.
2. Si GitHub va por delante, hace *fast-forward* y actualiza GitLab con
   `-o ci.skip`.
3. Si GitLab va por delante, empuja a GitHub.
4. Si hay divergencia, falla sin forzar la historia.
5. Si ya coinciden, los empujes son no-ops y no se produce ningún bucle.

Se retiró el `schedule` de `.github/workflows/mirror.yml` y se añadió la
variable `GITLAB_PUSH_TOKEN` para el empuje interno de recuperación.

La prueba de este recorrido se describe en el apartado 6.7.

### 6.7 Prueba del latido bidireccional (v1.0.1)

Para comprobar la recuperación se siguió este procedimiento:

1. Se publicó en GitLab el commit con el nuevo `.gitlab-ci.yml`, sin pipeline.
2. Se creó un commit nuevo solo en GitHub con el workflow de espejo
   desactivado, de modo que GitLab quedó por detrás.
3. Se lanzó el *pipeline schedule* de GitLab.
4. El pipeline detectó que GitHub iba por delante, hizo *fast-forward* de
   `main`, actualizó GitLab con `-o ci.skip` y confirmó que los dos SHA
   coincidían.
5. Se volvió a activar el workflow de GitHub.

Resultado: recuperación correcta y sin bucles.

Evidencia concreta:

- Commit creado solo en GitHub: `c552ec8`.
- GitLab se quedó en `cb2c435`.
- *Pipeline schedule* **3151660311**, correcta. El log muestra:
  `GitHub esta por delante: actualizando GitLab por fast-forward` y
  `Updating cb2c435..c552ec8`.
- Tras la ejecución, `main` era `c552ec8` en las dos plataformas.
- El empuje interno a GitLab generó la pipeline **3151661505**, que quedó
  `skipped` por `-o ci.skip`, sin bucles.

---

## 7. Reproducir la verificación

```bash
git clone https://github.com/BENDER35/mrmomo-recomendados.git
cd mrmomo-recomendados
dotnet test -c Release
dotnet run --project src/MrmomoRecomendados -c Release -- --per-type 3 --verbose

# Comparar el SHA de ambas plataformas
gh api repos/BENDER35/mrmomo-recomendados/commits/main --jq .sha
glab api projects/89848641/repository/commits/main \
  | python3 -c 'import json,sys; print(json.load(sys.stdin)["id"])'
```

---

## 8. Artefacto de release

El ZIP se genera con `scripts/build-release.sh 1.0.1` y contiene:

```text
mrmomo-recomendados-1.0.1/
├── windows-x64/
│   ├── MrmomoRecomendados.exe
│   └── run-windows.bat
├── linux-x64/
│   ├── MrmomoRecomendados
│   └── run-linux.sh
├── docs/
│   ├── MIRROR.md
│   ├── VERIFICACION.md
│   ├── ejemplo-recomendados.csv
│   ├── didactic-guide.en.md
│   ├── guia-didactica.es.md
│   └── guia-didactica.ast.md
├── README.md
├── README.en.md
├── README.ast.md
├── CHANGELOG.md
├── LICENSE
├── ejemplo-recomendados.csv
└── SHA256SUMS.txt
```

Comprobación tras extraer:

```bash
cd mrmomo-recomendados-1.0.1
sha256sum -c SHA256SUMS.txt
```

El hash del propio ZIP se publica junto al archivo en la release de GitHub, como
`mrmomo-recomendados-1.0.1.zip.sha256`.

---

## 9. Limitaciones conocidas

- La estructura HTML de la web puede cambiar; el parser lanza un error claro y
  se puede diagnosticar con `--verbose`.
- Las pruebas en Windows se hicieron con Wine y con un runner oficial de GitHub
  Actions; no se dispuso de una máquina física Windows en el momento de la
  verificación.
- El espejo replica `main` y las etiquetas, no *issues*, *merge requests*,
  wikis ni releases.
- Los tokens del espejo caducan según la política de cada plataforma; consulta
  [`MIRROR.md`](MIRROR.md).

---

## 10. Versión 1.0.2 (2026-12-07)

La release incorpora el logotipo de Mr. Momo en la web y publica tres
artefactos:

- `mrmomo-recomendados-1.0.2.zip`: binarios Linux y Windows, documentación,
  CSV de ejemplo y sumas internas.
- `mrmomo-recomendados_1.0.2_amd64.deb`: paquete Debian/Ubuntu con el binario
  Linux en `/usr/bin/mrmomo-recomendados`.
- `mrmomo-recomendados-1.0.2-windows-x64.exe`: ejecutable autocontenido de
  Windows x64.
- `SHA256SUMS`: sumas SHA-256 de los tres artefactos anteriores.

Comprobaciones:

```text
$ ./scripts/build-release.sh 1.0.2
Correctas! - Con error: 0, Superado: 26, Omitido: 0, Total: 26
MrmomoRecomendados 1.0.2
```

- El `.deb` se extrae con `dpkg-deb -x` y el binario responde `1.0.2`.
- El `.exe` se ejecuta con Wine y responde `1.0.2`.
- `sha256sum -c SHA256SUMS` valida los tres artefactos descargados.
- CI de GitHub Actions correcta en Ubuntu y Windows.
