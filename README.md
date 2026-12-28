<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/capturas/portada-dark.webp">
    <img src="docs/capturas/portada-light.webp" alt="BrewScada: una planta cervecera en la pantalla, del grano a la botella. La ventana con un lote en marcha y el registro de producción en PDF">
  </picture>
</p>

# BrewScada

Simulador de una planta cervecera para Windows, al estilo de una sala de control. Sigue cada lote desde que se muele la malta hasta que se llenan las botellas, lleva la cuenta de las materias primas y guarda el registro de producción en MongoDB.

[![CI](https://github.com/robertcanoe/BrewScada/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/robertcanoe/BrewScada/actions/workflows/ci.yml)
[![Versión](https://img.shields.io/github/v/release/robertcanoe/BrewScada?label=versi%C3%B3n&color=C9741D)](https://github.com/robertcanoe/BrewScada/releases/latest)
![Windows 11](https://img.shields.io/badge/Windows-11-0078D4)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![MongoDB 8](https://img.shields.io/badge/MongoDB-8-00684A)

Versión actual: **2.0.0** · [Descargar](https://github.com/robertcanoe/BrewScada/releases/latest/download/BrewScada-win-x64.zip) · [Novedades](CHANGELOG.md) · [Documentación](docs/README.md)

## Qué hace

| Parte | Qué ves | Qué puedes hacer |
| --- | --- | --- |
| **Producción** | Qué lote está en marcha y por dónde va la serie | Hacer diez lotes seguidos, pausarlos o terminar uno antes |
| **Etapas** | Molienda, cocción, fermentación y embotellado. Cada equipo se llena según avanza | Seguir 103 horas de planta en poco más de un minuto |
| **Materias primas** | Cuánto queda de malta, agua, lúpulo, levadura y botellas, y para cuántos lotes llega | Reponerlas |
| **Producto terminado** | Los lotes embotellados y el total de botellas | Vaciar el almacén |
| **Registro** | Todos los lotes, con su estado y sus fechas | Exportarlo a PDF |

Todo queda guardado en MongoDB y sigue ahí al volver a abrirlo. Si la conexión se corta, la planta no se para: lo pendiente se guarda al volver. Y si no tienes MongoDB, funciona igual, sin guardar nada.

## Empezar

1. **Descarga [BrewScada](https://github.com/robertcanoe/BrewScada/releases/latest/download/BrewScada-win-x64.zip)**, descomprímelo y abre `BrewScada.exe`. No hay que instalar nada más.
2. **Pulsa Empezar.** La planta se pone en marcha y hace la primera serie de lotes.
3. **¿Quieres que se guarde?** Pon en marcha [MongoDB](docs/instalacion.md#guardar-los-lotes-en-mongodb) y pulsa **Reintentar**.

También se puede [abrir en Linux](docs/instalacion.md#abrirlo-en-linux), con Wine. Para compilarlo, mira [Desarrollo](docs/desarrollo.md).

## Documentación

| Para usarlo | Por dentro |
| --- | --- |
| [Guía de uso](docs/guia.md), con capturas | [Arquitectura](docs/arquitectura.md) |
| [Instalación y actualización](docs/instalacion.md) | [Desarrollo, pruebas y publicación](docs/desarrollo.md) |
| [Historial de versiones](CHANGELOG.md) | [Qué se encontró en la versión 1](docs/informes/revision-version-1.md) |

Hecho por [Roberto Cano Estévez](https://robertcanoe.dev) y Carlos Castro.

**Sin licencia:** todos los derechos reservados. Puedes usar BrewScada y leer su código, pero no reutilizarlo. Las bibliotecas de terceros y sus licencias están en [LICENCIAS.txt](LICENCIAS.txt).
