#!/usr/bin/env bash
set -euo pipefail

VERSION="${1:-1.0.1}"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DIST="$ROOT/dist"
STAGE="$DIST/mrmomo-recomendados-$VERSION"
ZIP="$DIST/mrmomo-recomendados-$VERSION.zip"

echo "==> Limpiando $STAGE"
rm -rf "$STAGE" "$ZIP" "$ZIP.sha256"
mkdir -p "$STAGE"

echo "==> Ejecutando pruebas"
dotnet test "$ROOT/MrmomoRecomendados.slnx" -c Release

echo "==> Publicando Linux x64"
dotnet publish "$ROOT/src/MrmomoRecomendados/MrmomoRecomendados.csproj" \
  -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -p:DebugType=None -p:DebugSymbols=false \
  -o "$STAGE/linux-x64"

echo "==> Publicando Windows x64"
dotnet publish "$ROOT/src/MrmomoRecomendados/MrmomoRecomendados.csproj" \
  -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:DebugType=None -p:DebugSymbols=false \
  -o "$STAGE/windows-x64"

echo "==> Copiando documentación"
cp "$ROOT/README.md" "$STAGE/"
cp "$ROOT/README.en.md" "$STAGE/"
cp "$ROOT/README.ast.md" "$STAGE/"
cp "$ROOT/LICENSE" "$STAGE/"
cp "$ROOT/CHANGELOG.md" "$STAGE/" 2>/dev/null || true
mkdir -p "$STAGE/docs"
cp "$ROOT"/docs/*.md "$STAGE/docs/"
cp "$ROOT/docs/ejemplo-recomendados.csv" "$STAGE/ejemplo-recomendados.csv"

cat > "$STAGE/windows-x64/run-windows.bat" <<'BAT'
@echo off
setlocal
cd /d "%~dp0"
MrmomoRecomendados.exe %*
if errorlevel 1 (
    echo.
    echo El programa termino con errores. Revisa el mensaje anterior.
    pause
)
BAT

# El archivo .bat debe usar CRLF también cuando se genera en Linux.
sed -i 's/$/\r/' "$STAGE/windows-x64/run-windows.bat"

cat > "$STAGE/linux-x64/run-linux.sh" <<'SH'
#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")"
exec ./MrmomoRecomendados "$@"
SH

chmod +x "$STAGE/linux-x64/MrmomoRecomendados" "$STAGE/linux-x64/run-linux.sh"

echo "==> Generando sumas SHA-256"
(
  cd "$STAGE"
  find . -type f ! -name SHA256SUMS.txt -print0 \
    | LC_ALL=C sort -z \
    | xargs -0 sha256sum > SHA256SUMS.txt
)

echo "==> Creando ZIP"
(
  cd "$DIST"
  zip -9 -r "mrmomo-recomendados-$VERSION.zip" "mrmomo-recomendados-$VERSION"
  sha256sum "mrmomo-recomendados-$VERSION.zip" > "mrmomo-recomendados-$VERSION.zip.sha256"
)

echo
echo "Listo:"
echo "  $ZIP"
echo "  $ZIP.sha256"
echo
cat "$ZIP.sha256"
