#!/usr/bin/env python3
"""Crea el programa para Windows, listo para descomprimir y abrir: publicado/BrewScada-<versión>-win-x64.zip.

Uso:  python3 scripts/empaquetar.py

Se puede hacer desde Windows, Linux o macOS.
"""
import shutil
import subprocess
import sys
import zipfile
from pathlib import Path

RAIZ = Path(__file__).resolve().parents[1]
DESTINO = RAIZ / "publicado"
PROGRAMA = DESTINO / "BrewScada"


def main():
    version = subprocess.run([sys.executable, RAIZ / ".github/scripts/version.py"], check=True, capture_output=True, encoding="utf-8").stdout.strip()
    shutil.rmtree(PROGRAMA, ignore_errors=True)
    # Un único ejecutable con .NET y las bibliotecas dentro. Sin el analizador, que añadiría un paquete a los archivos de bloqueo.
    subprocess.run(["dotnet", "publish", "src/BrewScada.Escritorio", "-c", "Release", "-r", "win-x64", "-o", PROGRAMA, "-p:PublishSingleFile=true",
                    "-p:IncludeNativeLibrariesForSelfExtract=true", "-p:EnableCompressionInSingleFile=true",
                    "-p:EnableSingleFileAnalyzer=false"], cwd=RAIZ, check=True)
    shutil.copy(RAIZ / "LICENCIAS.txt", PROGRAMA)
    paquete = DESTINO / f"BrewScada-{version}-win-x64.zip"
    with zipfile.ZipFile(paquete, "w", zipfile.ZIP_DEFLATED, compresslevel=9) as zip_:
        for archivo in sorted(PROGRAMA.iterdir()):
            zip_.write(archivo, f"BrewScada/{archivo.name}")
    print(f"{paquete.relative_to(RAIZ)}: {', '.join(sorted(a.name for a in PROGRAMA.iterdir()))} · {paquete.stat().st_size / 1_048_576:.0f} MB")


if __name__ == "__main__":
    main()
