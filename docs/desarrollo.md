# Desarrollo

Cómo compilar, probar, documentar y publicar BrewScada. El diseño del código está en [Arquitectura](arquitectura.md).

- [Abrirlo](#abrirlo)
- [Pruebas](#pruebas)
- [La ventana, desde Linux](#la-ventana-desde-linux)
- [Integración continua](#integración-continua)
- [Versiones](#versiones)
- [Capturas de la documentación](#capturas-de-la-documentación)
- [Paquetes y licencias](#paquetes-y-licencias)
- [Cambiar cosas](#cambiar-cosas)
- [Normas](#normas)

## Abrirlo

Con el [SDK de .NET 10](https://dotnet.microsoft.com/download), en Windows:

```bash
git clone https://github.com/robertcanoe/BrewScada.git
cd BrewScada
dotnet run --project src/BrewScada.Escritorio
```

O abre `BrewScada.slnx` con Visual Studio 2026. La ventana se puede editar con su diseñador.

Desde Linux y macOS se compila todo igual, con `dotnet build BrewScada.slnx`, aunque [para abrir la ventana hace falta Wine](#la-ventana-desde-linux).

## Pruebas

```bash
dotnet test --solution BrewScada.slnx
```

Con eso basta en Windows. En Linux hay que ir proyecto a proyecto, porque los de la ventana solo funcionan en Windows:

```bash
dotnet test --project tests/BrewScada.Dominio.Pruebas
```

| Proyecto | Qué comprueba |
| --- | --- |
| `Dominio` | La receta, el almacén y la línea: que cada etapa gasta lo suyo una sola vez, que en pausa no pasa el tiempo y que da igual avanzar a pasitos que de golpe |
| `Aplicacion` | Que todo se guarda en orden, también si se corta la conexión, y que al abrir se sigue donde se dejó |
| `Infraestructura` | MongoDB de verdad, los datos que dejó la versión 1, el PDF y la configuración |
| `Escritorio` | La ventana: pulsa sus botones, lee lo que pone y mira que ningún texto se corte ni se salga |

Las de MongoDB se saltan si no saben dónde está. Cada una usa su propia base de datos y la borra al acabar:

```bash
docker run -d -p 127.0.0.1:27017:27017 mongo:8
BREWSCADA_PRUEBAS_MONGODB=mongodb://localhost:27017 dotnet test --project tests/BrewScada.Infraestructura.Pruebas
```

## La ventana, desde Linux

Con Wine se puede abrir el programa y pasar sus pruebas:

```bash
python3 scripts/empaquetar.py
wine publicado/BrewScada/BrewScada.exe
```

```bash
dotnet publish tests/BrewScada.Escritorio.Pruebas -r win-x64 -o /tmp/pruebas
wine /tmp/pruebas/BrewScada.Escritorio.Pruebas.exe
```

Es una buena aproximación, no lo mismo: la letra es otra, y alguna medida cambia. Lo que vale es lo que dice Windows en la integración continua.

## Integración continua

| Trabajo | Cuándo | Qué hace |
| --- | --- | --- |
| Compilar y probar en Linux | En cada *push* | Compila todo, comprueba el formato y las licencias, y pasa las pruebas con un MongoDB de verdad |
| Probar la ventana y el programa en Windows | En cada *push* | Pasa todas las pruebas, hace las capturas, empaqueta el programa y lo prueba como quien lo descarga: lo abre, lo usa sin base de datos y lo cierra |
| Documentación y versión | En cada *push* | Enlaces, capturas y que la versión sea la misma en todas partes |
| Publicar la versión | En `master`, si lo anterior pasa | Crea la versión con su `.zip`, si su número es nuevo |

Un aviso del compilador es un error, y un paquete con una vulnerabilidad conocida, también.

## Versiones

Tres números, como **2.0.0**: principal, novedades y arreglos. El [historial](../CHANGELOG.md) explica cuándo sube cada uno.

Para publicar una:

1. Sube `<Version>` en `Directory.Build.props`.
2. Añade la versión al principio de `CHANGELOG.md`, con su fecha. Escríbelo para quien usa el programa: es lo que saldrá como novedades.
3. Cambia **Versión actual** en el `README.md`.
4. Comprueba que todo coincide:

   ```bash
   .github/scripts/version.py check
   ```

5. Llévalo a `master`. Si pasa las pruebas, se crea la versión con el programa listo para descargar.

Cada número se publica una sola vez, y un cambio que solo toca la documentación no crea una versión. Si cambia el programa y te olvidas de subir el número, GitHub Actions deja un aviso.

## Capturas de la documentación

Las hacen las pruebas, con lotes inventados. Para renovarlas después de cambiar la ventana:

1. Sube la rama y descarga el artefacto **capturas** del trabajo de Windows. Si tienes Windows, las puedes hacer tú:

   ```powershell
   $env:CAPTURAS = "C:\capturas"; dotnet test --solution BrewScada.slnx
   ```

2. Ponles el marco y regenera la portada, con [Node](https://nodejs.org) 22 o posterior:

   ```bash
   node scripts/capturas/capturas.mjs <carpeta>
   ```

La primera vez descarga Playwright en una carpeta temporal: no se añade al proyecto. `.github/scripts/check-docs.py` avisa de enlaces rotos, de imágenes que sobran y de apartados que faltan en un índice.

Los dibujos de los equipos y los iconos van aparte, en [`arte`](../arte/README.md).

## Paquetes y licencias

Las versiones están en `Directory.Packages.props`, y las exactas de todo lo que arrastran, en los `packages.lock.json`. Para subir una:

1. Cámbiala, con dos semanas de publicada como poco, salvo que arregle un fallo de seguridad.
2. Mira si ha cambiado de licencia. **No valen las AGPL**, como iText: obligarían a publicar todo el programa con la suya.
3. Actualiza los bloqueos y la lista de licencias:

   ```bash
   dotnet restore BrewScada.slnx --force-evaluate
   python3 scripts/licencias.py
   ```

`python3 scripts/empaquetar.py` crea en `publicado/` el mismo `.zip` que se descarga.

## Cambiar cosas

**La receta o el ritmo de la simulación.** Está todo en `Receta.Lager`. La ventana, el almacén y el PDF se ajustan solos. En `RecetaPruebas` está lo que promete la [guía](guia.md#las-etapas): cámbialo a la vez.

**Una materia prima más**

1. Añádela a `Material`, con su nombre y su unidad; el compilador señala lo que falta.
2. Pon cuánta cabe en `Almacen.Lleno` y qué etapa la gasta en `Receta.Lager`.
3. Dibuja su icono en `arte/` y añade su `NivelMaterial` a la ventana.

**Algo más que guardar.** Los campos nuevos tienen que admitir que falten: si no, quien actualice no podría abrir lo que tenía. Y guardarlos dos veces tiene que dejarlo igual que una.

## Normas

- Todo en español: código, comentarios, textos y documentación. Los nombres del código, sin tildes ni eñes.
- Los comentarios explican el porqué, no el qué.
- La ventana no decide: lo que se pueda probar sin abrirla va en otra capa.
- Las pruebas se llaman como lo que comprueban, en una frase.
- El repositorio es público: nada de contraseñas ni de direcciones de bases de datos reales.
- Los dibujos son propios. No se usan imágenes de otros.
