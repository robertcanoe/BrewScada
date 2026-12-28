# Historial de versiones

Cada versión lleva tres números, como **2.0.0**:

- El primero cambia si el programa se rehace o deja de entender lo que tenías guardado.
- El segundo, cuando trae algo nuevo.
- El tercero, cuando solo mejora o arregla lo que ya había.

La ves en el título de la ventana.

## 2.0.0 · 28 de diciembre de 2026

BrewScada se rehace por dentro y por fuera. Lo que guardó la versión 1 se conserva y se pone al día solo.

Nuevo:

- **La planta se ve funcionar.** Cada equipo se llena según avanza su etapa, y cada materia prima enseña cuánto queda y para cuántos lotes llega.
- **Se puede usar sin MongoDB.** Dice que no se está guardando nada y deja reintentarlo. Antes, la ventana tardaba medio minuto en dar un error.
- **Reponer** las materias primas y **Vaciar** el producto terminado.
- El almacén, los lotes y las botellas siguen ahí al volver a abrir el programa.
- La planta tiene su propio reloj, y cada lote empieza cuando acaba el anterior.
- Programa listo para descargar, sin instalar nada más.
- [Documentación completa](https://github.com/robertcanoe/BrewScada/blob/master/docs/README.md), con capturas, y versiones numeradas.

Mejoras:

- La ventana se adapta a cualquier tamaño de pantalla y a la escala de Windows.
- Si se corta la conexión con MongoDB, la planta sigue y lo pendiente se guarda al volver.
- El PDF lleva un resumen y el estado de cada lote, con las fechas en hora local.
- Cada botón se activa solo cuando sirve para algo.
- Al salir con un lote en marcha, pregunta.

Arreglos:

- Parar un lote a mitad de una etapa gastaba dos veces sus materias primas.
- En pausa, al acabar un lote empezaba igualmente el siguiente.
- El aviso de que queda poco no saltaba nunca, y el almacén podía quedar en negativo.
- Todos los lotes constaban como empezados, aunque hubieran terminado, y el primero de cada serie salía repetido.
- De cada lote se descontaban 900 botellas en lugar de las 1.000 que se usan, y al acabar la serie decía 10.000 cuando eran 9.000.
- Las imágenes no se veían en el programa compilado.
- A la escala normal de Windows, los botones y los paneles recortaban sus textos.

## 1.0.0 · 24 de marzo de 2025

La primera versión: lotes que pasan por molienda, cocción, fermentación y embotellado, con hasta diez seguidos, inventario de materias primas, registro en MongoDB y exportación a PDF.
