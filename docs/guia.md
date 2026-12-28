# Guía de uso

Todo lo que se ve en BrewScada, parte por parte. Los lotes de las capturas son inventados.

- [De un vistazo](#de-un-vistazo)
- [Hacer cerveza](#hacer-cerveza)
- [Las etapas](#las-etapas)
- [El reloj de la planta](#el-reloj-de-la-planta)
- [Las materias primas](#las-materias-primas)
- [El producto terminado](#el-producto-terminado)
- [El registro en PDF](#el-registro-en-pdf)
- [Sin MongoDB, o si se corta la conexión](#sin-mongodb-o-si-se-corta-la-conexión)
- [Salir](#salir)
- [Con el teclado](#con-el-teclado)
- [Lo que BrewScada no hace](#lo-que-brewscada-no-hace)

## De un vistazo

<img src="capturas/en-marcha.webp" width="860" alt="La ventana con un lote a medio embotellar: el control de la producción, las materias primas, las cuatro etapas y el producto terminado">

| Parte | Qué hay |
| --- | --- |
| **Arriba** | Dónde se está guardando todo, la hora en la planta y la hora de verdad |
| **Producción** | Qué está haciendo la planta y los botones para llevarla |
| **Materias primas** | Cuánto queda de cada una y para cuántos lotes llega |
| **Las etapas** | El recorrido del lote, de izquierda a derecha y hacia abajo |
| **Producto terminado** | Los lotes que ya están embotellados |

Casi todo es gris a propósito, como en una sala de control: el **ámbar** dice dónde está el lote, el **verde** lo que ya ha terminado, y el **rojo** se guarda para lo que pide que hagas algo.

## Hacer cerveza

<img src="capturas/inicio.webp" width="860" alt="La planta parada y con el almacén lleno, lista para empezar">

Pulsa **Empezar** y la planta hace una serie de diez lotes, uno detrás de otro. Cada uno tarda 77 segundos y medio, y da 900 botellas de un litro.

| Botón | Qué hace |
| --- | --- |
| **Empezar** | Pone en marcha una serie. Hace falta que haya materias primas para un lote, por lo menos |
| **Pausar** y **Continuar** | Para el tiempo de la planta y lo sigue donde estaba |
| **Terminar lote** | Completa de golpe el lote en marcha y para la planta. Gasta y produce lo mismo que si hubiera acabado a su ritmo |

La planta se para sola al terminar la serie, o antes si las materias primas no llegan para otro lote.

<img src="capturas/en-pausa.webp" width="860" alt="La planta en pausa a mitad de la fermentación, con el botón de continuar destacado">

## Las etapas

| Etapa | En la planta | En pantalla | Gasta | Se aprovecha |
| --- | :-: | :-: | --- | --- |
| **Molienda** | 1 h | 7,5 s | 200 kg de malta | 180 kg |
| **Cocción** | 2 h | 15 s | 1.200 L de agua y 3 kg de lúpulo | 1.080 L y 2,7 kg |
| **Fermentación** | 96 h | 15 s | 0,75 kg de levadura | 0,675 kg |
| **Embotellado** | 4 h | 30 s | 1.000 botellas | 900 |
| Camino del almacén | — | 10 s | — | — |

Una hora en la planta son 7,5 segundos en pantalla. La fermentación es la excepción: a ese ritmo duraría doce minutos, así que va más deprisa.

En cada etapa se pierde un 10 %. Es lo que enseña la flecha de cada tarjeta: de 200 kg de malta se aprovechan 180.

## El reloj de la planta

Un lote dura 103 horas, algo más de cuatro días. Como en pantalla pasa en poco más de un minuto, la planta tiene su propio reloj, que se ve arriba, y las fechas de los lotes son las suyas.

La primera serie empieza a la hora de verdad. Después, **cada lote empieza cuando acaba el anterior**, porque la planta no puede hacer dos a la vez. Por eso, tras unas cuantas series, su reloj va semanas por delante.

## Las materias primas

Cada una enseña cuánto queda, una marca donde empieza a ser poco y lo que gasta un lote. Con el almacén lleno hay para diez.

<img src="capturas/serie-terminada.webp" width="860" alt="La serie terminada, con todas las materias primas a cero y en rojo, y el botón de reponer destacado">

Lo que no llega para otro lote se pone en rojo. **Reponer** lo llena todo, también con la planta en marcha.

## El producto terminado

Los lotes embotellados, del más nuevo al más antiguo, con el total de botellas. **Vaciar** las saca del almacén, después de preguntar. Los lotes no se borran: siguen en el registro.

## El registro en PDF

<img src="capturas/informe.webp" width="430" alt="Una página del registro: los lotes terminados, las botellas producidas y la lista de lotes con su estado y sus fechas">

**Exportar a PDF** guarda todos los lotes que se han hecho, también los interrumpidos y los que ya no están en el almacén.

## Sin MongoDB, o si se corta la conexión

<img src="capturas/sin-mongodb.webp" width="860" alt="La planta funcionando sin base de datos, con el aviso de que no se guardará nada">

**Si no lo encuentra al abrir**, lo dice y puedes usar la planta igualmente, pero lo que hagas se pierde al cerrar. Cuando lo tengas en marcha, pulsa **Reintentar**: se abre lo que hubiera guardado, en lugar de lo que hay en pantalla. En la [guía de instalación](instalacion.md#guardar-los-lotes-en-mongodb) está cómo ponerlo.

<img src="capturas/conexion-cortada.webp" width="860" alt="La planta en marcha con la conexión cortada, y los cambios que quedan por guardar">

**Si se corta a mitad**, la planta sigue. Los cambios se van juntando y se guardan solos, y en orden, en cuanto vuelve.

## Salir

Con un lote en marcha, BrewScada pregunta antes. Si sales, ese lote queda como **interrumpido**, y lo que ha gastado no vuelve al almacén. Si quedan cambios sin guardar, también lo dice y deja esperar.

Si el ordenador se apaga de golpe no se estropea nada: al volver a abrir, el lote que estaba a medias consta como interrumpido.

## Con el teclado

| Teclas | Qué hacen |
| --- | --- |
| **Intro** o **Espacio** | El botón que está marcado. Al abrir es **Empezar**, y con la planta en marcha, **Pausar** |
| **Tab** | Pasar al siguiente botón |
| **Alt** y una letra | Pulsar un botón sin buscarlo: **Alt + E** para empezar, **Alt + P** para pausar. Al pulsar Alt se subraya la de cada uno |

## Lo que BrewScada no hace

- **No controla una planta de verdad.** Es una simulación: no habla con autómatas ni con sensores.
- **No tiene más recetas.** Hace una lager, siempre igual.
- **No se puede usar desde dos ordenadores a la vez** con la misma base de datos.
- **No sale a internet.** Solo habla con tu MongoDB. No tiene cuentas ni manda datos a nadie.
