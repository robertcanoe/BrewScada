#!/bin/bash
# Publica la versión del proyecto con su programa para Windows y sus novedades de CHANGELOG.md. Cada número se publica
# una sola vez: si ya existe, no hace nada.
# Uso: publish-version.sh <fichero .zip>
set -euo pipefail

package="$1"
scripts="$(dirname "$0")"
version="$("$scripts/version.py")"
tag="v$version"

if gh release view "$tag" > /dev/null 2>&1; then
  echo "BrewScada $version ya está publicada"
  git fetch --quiet --depth 1 origin "refs/tags/$tag:refs/tags/$tag"
  if ! git diff --quiet "$tag" HEAD -- src Directory.Packages.props; then
    echo "::warning::El programa ha cambiado desde la $version. Para publicarlo, sube <Version> y cuenta sus novedades en CHANGELOG.md"
  fi
  exit 0
fi

gh release create "$tag" "$package" \
  --target "$GITHUB_SHA" \
  --title "BrewScada $version" \
  --latest \
  --notes "$("$scripts/version.py" notes)

---

Para Windows de 64 bits. Descomprime **$(basename "$package")** y abre \`BrewScada.exe\`: no hay que instalar nada más. En la [guía de instalación](https://github.com/$GITHUB_REPOSITORY/blob/HEAD/docs/instalacion.md) está cómo guardar los lotes en MongoDB.

SHA-256: \`$(sha256sum "$package" | cut -d ' ' -f 1)\`"
