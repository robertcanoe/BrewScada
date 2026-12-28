# Instalación y actualización

- [Qué necesitas](#qué-necesitas)
- [Instalarlo en Windows](#instalarlo-en-windows)
- [Guardar los lotes en MongoDB](#guardar-los-lotes-en-mongodb)
- [Abrirlo en Linux](#abrirlo-en-linux)
- [Actualizar](#actualizar)
- [Si algo falla](#si-algo-falla)
- [Quitarlo](#quitarlo)

## Qué necesitas

- **Windows 11** de 64 bits, o Linux con [Wine](#abrirlo-en-linux). En Windows 10 debería funcionar, pero Microsoft ya no lo mantiene.
- **MongoDB**, si quieres que los lotes se guarden. Sin él, la planta funciona igual y se olvida de todo al cerrarla.

No hace falta instalar .NET: va dentro del programa.

## Instalarlo en Windows

1. Descarga [BrewScada-win-x64.zip](https://github.com/robertcanoe/BrewScada/releases/latest/download/BrewScada-win-x64.zip).
2. Descomprímelo donde quieras.
3. Abre `BrewScada.exe`.

La primera vez, **Windows avisará de que no conoce el programa**, porque no lleva una firma comprada. Pulsa «Más información» y después «Ejecutar de todas formas». Si quieres asegurarte de que es el que se publicó, compara su suma SHA-256 con la que pone en la [página de la versión](https://github.com/robertcanoe/BrewScada/releases/latest):

```powershell
Get-FileHash BrewScada-win-x64.zip
```

## Guardar los lotes en MongoDB

Si MongoDB está en el mismo ordenador y en su puerto de siempre, no hay nada que configurar: BrewScada lo encuentra solo y crea lo que necesita.

Para instalarlo en Windows, descarga **MongoDB Community Server** de [su página](https://www.mongodb.com/try/download/community) y déjalo como servicio, que es la opción que viene marcada. Con Docker, en cualquier sistema:

```bash
docker run -d --name mongodb -p 127.0.0.1:27017:27017 -v mongodb:/data/db mongo:8
```

Con `127.0.0.1` solo se puede entrar desde tu ordenador. No lo quites: MongoDB va sin contraseña, y sin eso lo podría abrir cualquiera de tu red.

Si está en otro sitio, cambia la dirección en `appsettings.json`, que está junto al programa:

```json
{
  "MongoDB": {
    "Conexion": "mongodb://localhost:27017",
    "BaseDatos": "BrewScada"
  }
}
```

Si la dirección lleva usuario y contraseña, es mejor no dejarla escrita ahí. Ponla en la variable de entorno `BREWSCADA_MONGODB`, que manda sobre el archivo:

```powershell
setx BREWSCADA_MONGODB "mongodb://usuario:contraseña@servidor:27017"
```

**Un solo programa por base de datos.** En el mismo ordenador no se puede abrir dos veces, pero desde dos ordenadores a la vez se pisarían el almacén.

## Abrirlo en Linux

BrewScada es un programa de Windows, pero funciona con Wine. En Ubuntu:

```bash
sudo apt install wine
unzip BrewScada-win-x64.zip
wine BrewScada/BrewScada.exe
```

Si Wine pregunta por *Mono* la primera vez, puedes cancelarlo: no hace falta. El MongoDB de tu Linux, o el de Docker, le vale igual.

## Actualizar

1. Cierra BrewScada.
2. Descarga la versión nueva y descomprímela en lugar de la anterior.
3. Si habías cambiado `appsettings.json`, vuelve a poner tu dirección.

Los lotes y el almacén están en MongoDB, así que se conservan. Lo que guardó la versión 1 también: se pone al día la primera vez que abres la 2. Como aquella no apuntaba si un lote había acabado, se dan por terminados los que dejaron botellas, y por interrumpidos los demás.

## Si algo falla

| Qué pasa | Qué hacer |
| --- | --- |
| «MongoDB no responde» | No está instalado o no está en marcha. En Windows, busca **Servicios** en el menú Inicio y arranca «MongoDB Server». Después pulsa **Reintentar** |
| «La dirección de MongoDB no está bien escrita» | Tiene que empezar por `mongodb://` o `mongodb+srv://`. Mira `appsettings.json` y la variable `BREWSCADA_MONGODB` |
| «MongoDB no acepta el usuario o la contraseña» | Revísalos en la dirección. Si llevan signos como `@` o `/`, hay que escribirlos codificados: `%40`, `%2F` |
| «MongoDB pide un usuario con permiso» | Está protegido y la dirección no lleva usuario, o el que lleva no puede usar esa base de datos |
| «appsettings.json no está bien escrito» | Falta o sobra una coma o unas comillas cerca de la línea que dice |
| «No se ha podido guardar el PDF» | Lo tienes abierto en otro programa, o no puedes escribir en esa carpeta |
| «No se ha podido abrir el PDF» | Está guardado donde dice, pero falta un programa para verlo. Un navegador sirve |
| Al abrirlo no pasa nada | Ya estaba abierto: mira en la barra de tareas |
| «BrewScada tiene que cerrarse por un fallo inesperado» | Los detalles están en `%LOCALAPPDATA%\BrewScada\errores.log`. No lleva contraseñas |

## Quitarlo

Borra la carpeta del programa y, si quieres, la de `%LOCALAPPDATA%\BrewScada`, donde solo hay errores. Los lotes siguen en MongoDB, en la base de datos `BrewScada`.
