# Dibujos

Los equipos de la planta, las materias primas y el icono de BrewScada. Son propios, hechos a mano en SVG.

| Dibujos | Para qué |
| --- | --- |
| `molienda.svg`, `coccion.svg`, `fermentacion.svg`, `embotellado.svg` | Las cuatro etapas |
| `malta.svg`, `agua.svg`, `lupulo.svg`, `levadura.svg`, `botellas.svg` | Las materias primas |
| `brewscada.svg` | El icono de la ventana y del programa |

## Cambiarlos

Edita el SVG y vuelve a generar lo que usa el programa, con [Node](https://nodejs.org) 22 o posterior:

```bash
node arte/generar.mjs
```

Deja en `src/BrewScada.Escritorio/Recursos` los PNG y el `.ico`, con todos sus tamaños. La primera vez descarga Playwright en una carpeta temporal.

## Cómo se llenan los equipos

En cada uno, lo que lleva dentro está en un grupo con `class="lleno"`. De ahí salen dos imágenes, con ese grupo y sin él, y el programa enseña la llena solo hasta donde llega el nivel.

Si mueves el hueco de un equipo, cambia también sus medidas en `src/BrewScada.Escritorio/Dibujo/Equipo.cs`: dónde está el nivel cuando está vacío y cuando está lleno, en las unidades del dibujo, que mide 400 × 300. El embotellado tiene cinco huecos, uno por botella, y se llenan de uno en uno.
