#!/usr/bin/env bash
set -euo pipefail

VERSION="${1:-1.0.2}"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DIST="$ROOT/dist"
STAGE="$DIST/mrmomo-recomendados-$VERSION"
ZIP="$DIST/mrmomo-recomendados-$VERSION.zip"
EXE="$DIST/mrmomo-recomendados-$VERSION-windows-x64.exe"
DEB_NAME="mrmomo-recomendados_${VERSION}_amd64"
DEB="$DIST/$DEB_NAME.deb"
SUMS="$DIST/SHA256SUMS"

echo "==> Limpiando $STAGE"
rm -rf "$STAGE" "$ZIP" "$ZIP.sha256" "$EXE" "$DEB" "$SUMS" "$DIST/deb"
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

echo "==> Copiando .exe independiente"
cp "$STAGE/windows-x64/MrmomoRecomendados.exe" "$EXE"

echo "==> Generando paquete .deb"
PKG="$DIST/deb/$DEB_NAME"
install -d "$PKG/DEBIAN" \
  "$PKG/usr/bin" \
  "$PKG/usr/share/doc/mrmomo-recomendados"

cp "$STAGE/linux-x64/MrmomoRecomendados" "$PKG/usr/bin/mrmomo-recomendados"
chmod 755 "$PKG/usr/bin/mrmomo-recomendados"
cp "$ROOT/README.md" "$ROOT/README.en.md" "$ROOT/README.ast.md" \
  "$ROOT/CHANGELOG.md" "$ROOT/LICENSE" \
  "$PKG/usr/share/doc/mrmomo-recomendados/"
cp "$ROOT"/docs/*.md "$ROOT/docs/ejemplo-recomendados.csv" \
  "$PKG/usr/share/doc/mrmomo-recomendados/"

cat > "$PKG/DEBIAN/control" <<EOF
Package: mrmomo-recomendados
Version: $VERSION
Section: utils
Priority: optional
Architecture: amd64
Depends: libc6, libgcc-s1, libstdc++6, zlib1g
Recommends: libicu72 | libicu74 | libicu76
Maintainer: BENDER35 <bender35@users.noreply.github.com>
Homepage: https://github.com/BENDER35/mrmomo-recomendados
Description: Extrae libros recomendados de Mr. Momo
 Aplicación de consola .NET autocontenida que descarga el catálogo público
 de mrmomo.es, agrupa los libros y exporta una selección a CSV.
EOF

dpkg-deb --build --root-owner-group "$PKG" "$DEB"
dpkg-deb --info "$DEB" >/dev/null

echo "==> Comprobando el .deb extraído"
EXTRACT="$DIST/deb/extract"
rm -rf "$EXTRACT"
dpkg-deb -x "$DEB" "$EXTRACT"
"$EXTRACT/usr/bin/mrmomo-recomendados" --version

echo "==> Generando sumas SHA-256 de los artefactos"
(
  cd "$DIST"
  sha256sum "$(basename "$ZIP")" "$(basename "$EXE")" "$(basename "$DEB")" \
    > "$SUMS"
  cat "$SUMS"
)

echo
echo "Listo:"
echo "  $ZIP"
echo "  $ZIP.sha256"
echo "  $EXE"
echo "  $DEB"
echo "  $SUMS"
