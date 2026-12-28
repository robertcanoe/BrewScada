# Revisión de la versión 1

Hecha el 28 de diciembre de 2026, antes de rehacer el programa como [2.0.0](../../CHANGELOG.md). Es una foto de aquel momento: todo lo que hay aquí está ya corregido.

- [Cómo se revisó](#cómo-se-revisó)
- [Fallos](#fallos)
- [Organización del código](#organización-del-código)
- [Documentación](#documentación)
- [Lo que se conservó](#lo-que-se-conservó)

## Cómo se revisó

Se leyó todo el código y después se ejecutó tal cual, en Wine y contra un MongoDB 8 de verdad, para confirmar los fallos. Lo que quedó en la base de datos se guardó: son los datos con los que las pruebas comprueban que la versión 2 entiende a la 1.

| Se dice que está | Cuando |
| --- | --- |
| **Visto** | Pasó al ejecutarla |
| **Leído** | Se deduce del código, sin haberlo provocado |

## Fallos

### En la producción

| Fallo | Cómo se supo | Ahora |
| --- | --- | --- |
| Parar un lote a mitad de una etapa gastaba sus materias primas dos veces | Visto: al parar en la cocción, el agua bajó 2.400 L y no 1.200, y el lúpulo 6 kg y no 3 | Parar y seguir pasan por el mismo código |
| En pausa, al acabar un lote empezaba igualmente el siguiente | Visto: 11 segundos después de pausar había un lote más en la base de datos | En pausa no pasa el tiempo |
| El avance se descuadraba después de una pausa, y arrastraba el error a los lotes siguientes | Leído: el tiempo en pausa no se ponía a cero entre un lote y otro | El avance sale del propio lote, no del reloj |
| Se descontaban 900 botellas por lote, cuando se usan 1.000 | Visto: quedaban 9.100 después de un lote | Se gastan 1.000 y salen 900 |
| Al acabar la serie decía que había 10.000 botellas | Leído: el texto era fijo, y salen 9.000 | Se cuentan |
| Se podía empezar sin materias primas, y el almacén quedaba en negativo | Leído: nadie comprobaba si llegaban | No empieza un lote que no pueda acabar |
| En una serie, los lotes se solapaban: en pantalla empezaban todos «ahora» y en la base de datos, uno detrás de otro | Leído | Cada lote empieza cuando acaba el anterior, también en pantalla |

### En lo que se guardaba

| Fallo | Cómo se supo | Ahora |
| --- | --- | --- |
| El almacén no se guardaba nunca: en MongoDB seguía siempre lleno | Visto | Se guarda en cada cambio y se recupera al abrir |
| Por eso el aviso de que queda poco no podía saltar | Leído: miraba las cantidades de MongoDB | Mira lo que hay de verdad |
| Todos los lotes se quedaban como empezados | Visto | Terminado, interrumpido o en marcha |
| El primer lote de cada serie se guardaba dos veces | Visto | Una vez |
| Los lotes terminados no se veían al volver a abrir | Leído: se guardaban, pero no se leían | Se recuperan |
| Las botellas y su fecha se guardaban en una frase | Visto | Son un número y una fecha |
| El PDF ponía las horas en UTC, una o dos menos que en España | Leído | En hora local |

### En la ventana

| Fallo | Cómo se supo | Ahora |
| --- | --- | --- |
| Sin MongoDB no se veía nada durante 30 segundos, y después salía un error técnico en inglés | Visto | Se abre igualmente, lo dice y se puede usar |
| Las ocho imágenes salían rotas | Visto: no se copiaban al compilar, y solo aparecían si se ejecutaba desde la carpeta del proyecto | Van dentro del programa |
| Los botones y los paneles recortaban sus textos, y algunas cantidades salían fuera de su sitio | Visto, a la escala del 100 %: las medidas eran fijas, para una pantalla al 150 % | Se adapta a cualquier tamaño y escala |
| La ventana se quedaba parada un segundo entre lotes y mientras guardaba | Leído: esperaba en el mismo hilo que la dibuja | Se guarda en segundo plano |
| No había forma de reponer el almacén ni de vaciar el producto terminado | Leído: el código estaba, pero su botón ya no | Tienen su botón |
| Si el PDF estaba abierto en otro programa, fallaba | Leído | Lo explica |

## Organización del código

- **Un formulario de 1.145 líneas** lo hacía todo: la simulación, la base de datos, los textos y los botones. No se podía probar nada sin abrir la ventana, y no había pruebas.
- **La misma lógica, dos veces.** Las etapas estaban escritas una vez para avanzar y otra para parar. De ahí venía el doble gasto.
- **Nombres sin significado**, como `label7`, `button3` o `Form1`, con un segundo juego de variables para saber cuál era cada uno.
- **Código que no se usaba:** cuatro métodos, un generador de números al azar y trece funciones vacías.
- **Mensajes a una consola que no existe**, veinte por segundo.
- **Paquetes:** iTextSharp está hecho para .NET Framework y tiene licencia AGPL. El soporte de .NET 8 terminó en noviembre de 2026.
- **La dirección de MongoDB**, escrita en el código.

Cómo quedó está en [Arquitectura](../arquitectura.md).

## Documentación

El README pedía .NET Framework 4.7.2 y permisos de administrador, y no hacían falta: era .NET 8. Las órdenes para clonarlo no llevaban `git clone`, y nombraba un archivo que no existía.

## Lo que se conservó

La idea y sus números: las cuatro etapas, sus tiempos y cantidades, la merma del 10 %, las series de diez lotes, el recorrido de la planta en la pantalla y las colecciones de MongoDB. Quien tuviera lotes de la versión 1 los sigue viendo.
