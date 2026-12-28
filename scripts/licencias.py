#!/usr/bin/env python3
"""Escribe LICENCIAS.txt: los programas de otras personas que van dentro de BrewScada y el texto de sus licencias.

Uso, después de «dotnet restore»:  python3 scripts/licencias.py
"""
import json
import os
import re
import xml.etree.ElementTree as ET
from pathlib import Path

RAIZ = Path(__file__).resolve().parents[1]
PAQUETES = Path(os.environ.get("NUGET_PACKAGES", Path.home() / ".nuget/packages"))
RAYA = "=" * 100
# Estos dos paquetes no dicen su licencia de forma que se pueda leer sola
A_MANO = {"QuestPDF": "Licencia Community de QuestPDF", "Microsoft.Extensions.Logging.Abstractions": "Apache-2.0"}

MIT = """Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE."""

BSD3 = """Redistribution and use in source and binary forms, with or without modification, are permitted provided that the following conditions are met:

   * Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer.
   * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the documentation and/or other materials provided with the distribution.
   * Neither the name of Google Inc. nor the names of its contributors may be used to endorse or promote products derived from this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE."""


def leer(ruta):
    return ruta.read_text(encoding="utf-8-sig").strip()


def paquetes():
    """Los que usa el programa, con su licencia y sus derechos de autor."""
    dependencias = json.loads(leer(RAIZ / "src/BrewScada.Escritorio/packages.lock.json"))["dependencies"]
    vistos = {n: d["resolved"] for grupo in dependencias.values() for n, d in grupo.items() if d["type"] != "Project"}
    for nombre, version in sorted(vistos.items(), key=lambda x: x[0].lower()):
        carpeta = PAQUETES / nombre.lower() / version
        meta = ET.fromstring(re.sub(r'\sxmlns="[^"]+"', "", leer(next(carpeta.glob("*.nuspec"))))).find("metadata")
        licencia = A_MANO.get(nombre) or meta.findtext("license[@type='expression']")
        if not licencia:
            raise SystemExit(f"No se sabe qué licencia tiene {nombre} {version}")
        yield nombre, version, licencia, " ".join((meta.findtext("copyright") or meta.findtext("authors")).split())


def main():
    lista = list(paquetes())
    quest = PAQUETES / "questpdf" / next(v for n, v, _, _ in lista if n == "QuestPDF")
    externas = quest / "ExternalDependencyLicenses"
    lato = leer(externas / "lato.txt")
    partes = ["PROGRAMAS DE OTRAS PERSONAS QUE VAN DENTRO DE BREWSCADA\n\nCada uno se usa según su licencia. Los textos completos están a continuación.\n"
              "Este archivo lo escribe scripts/licencias.py a partir de los paquetes que se usan de verdad.\n"]
    partes += [f"{nombre} {version}\n    {licencia} · {derechos}" for nombre, version, licencia, derechos in lista]
    partes += [".NET\n    MIT · Copyright (c) .NET Foundation and Contributors (https://github.com/dotnet/dotnet/blob/main/THIRD-PARTY-NOTICES.txt)", f"Lato\n    OFL-1.1 · {lato.splitlines()[0]}"]

    def seccion(titulo, cuerpo):
        partes.append(f"\n{RAYA}\n{titulo}\n{RAYA}\n\n{cuerpo}\n")

    seccion("LICENCIA MIT (los señalados con «MIT», cada uno con sus derechos de autor)", MIT)
    seccion("LICENCIA BSD DE TRES CLÁUSULAS (Snappier)", BSD3)
    seccion("LICENCIA APACHE 2.0 (los señalados con «Apache-2.0»)", leer(externas / "qpdf.txt"))
    seccion("SIL OPEN FONT LICENSE 1.1 (letra Lato)", lato[lato.index("-" * 59):])
    seccion("QuestPDF", leer(quest / "LICENSE.md"))
    for archivo in sorted(externas.glob("*.txt")):
        if archivo.stem not in ("readme", "lato", "qpdf"):
            seccion(f"{archivo.stem} (dentro de QuestPDF)", leer(archivo))
    texto = "\n".join(linea.rstrip() for linea in "\n".join(partes).splitlines()) + "\n"
    (RAIZ / "LICENCIAS.txt").write_text(texto, encoding="utf-8", newline="\n")
    print(f"LICENCIAS.txt: {len(lista) + 2} componentes")


if __name__ == "__main__":
    main()
