# Arquitectura

Cómo está hecho BrewScada por dentro y por qué. Para compilarlo, probarlo y publicarlo, mira [Desarrollo](desarrollo.md).

- [De un vistazo](#de-un-vistazo)
- [Carpetas](#carpetas)
- [La línea de producción](#la-línea-de-producción)
- [Guardar sin esperar](#guardar-sin-esperar)
- [La base de datos](#la-base-de-datos)
- [La ventana](#la-ventana)
- [Errores](#errores)
- [Decisiones que conviene conocer](#decisiones-que-conviene-conocer)

## De un vistazo

C# y .NET 10, con la ventana en Windows Forms y los datos en MongoDB. Cuatro proyectos, y cada uno solo conoce a los que tiene debajo:

```mermaid
flowchart TB
    subgraph Escritorio["Escritorio · solo Windows"]
        V[VentanaPrincipal<br/>botones y textos]
        C[Controles y dibujos]
    end
    subgraph Infraestructura
        M[RegistroMongo]
        I[InformeProduccion<br/>PDF]
    end
    subgraph Aplicacion["Aplicación"]
        S[ServicioProduccion]
        G[ColaGuardado]
        R([IRegistroPlanta])
    end
    subgraph Dominio
        L[LineaProduccion]
        A[Receta · Almacen · Lote]
    end
    V --> C
    V --> S
    V --> I
    S --> L --> A
    S --> G --> R
    M -.->|cumple| R
    M --> DB[(MongoDB)]
```

La ventana no decide nada: pasa los botones al servicio y, veinte veces por segundo, enseña cómo está la planta. Por eso casi todo se prueba sin abrirla, y en cualquier sistema.

## Carpetas

```text
src/
├── BrewScada.Dominio/           La receta, el almacén, los lotes y la línea. No depende de nada
├── BrewScada.Aplicacion/        Une la línea con el tiempo y con lo que se guarda. Los textos comunes
├── BrewScada.Infraestructura/   MongoDB, el PDF, la configuración y el diario de errores
└── BrewScada.Escritorio/        La ventana
    ├── Controles/               Tarjetas, niveles, botones y colores
    ├── Dibujo/                  Los equipos que se llenan
    └── Recursos/                Las imágenes, que salen de arte/
tests/                           Un proyecto de pruebas por cada uno de los anteriores
arte/                            Los dibujos originales, en SVG
scripts/                         Empaquetar el programa, reunir las licencias y renovar las capturas
docs/                            Esta documentación
.github/                         Integración continua y publicación
```

## La línea de producción

`LineaProduccion` es el corazón del programa: qué lote hay en la planta, por qué etapa va y qué gasta.

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Parada
    Parada --> EnMarcha: Empezar
    EnMarcha --> EnPausa: Pausar
    EnPausa --> EnMarcha: Continuar
    EnMarcha --> EnMarcha: acaba un lote y hay para otro
    EnMarcha --> Parada: serie completa, sin material<br/>o Terminar lote
    EnPausa --> Parada: Terminar lote
```

**No tiene reloj ni temporizadores.** El tiempo se lo da quien la usa, con `Avanzar`, y el resultado es el mismo a pasos de 50 milisegundos que de golpe. De ahí sale casi todo lo demás:

- Una pausa es no darle tiempo. No hay nada que congelar ni que recalcular después.
- Terminar un lote es hacer seguidas las etapas que le faltan, por el mismo camino de siempre. No puede gastar de más.
- Las pruebas hacen una serie entera en un instante, y paran un lote en 155 momentos distintos para comprobar que siempre gasta lo mismo.

Antes de cada lote comprueba que el almacén llega para uno entero. Como nadie más gasta, nunca queda en negativo.

`Almacen` y `Lote` no cambian nunca: gastar o terminar crea otros. Así se pueden guardar en segundo plano mientras la planta sigue, sin copiarlos y sin que nadie los toque a la vez.

## Guardar sin esperar

```mermaid
sequenceDiagram
    actor U as Usuario
    participant V as Ventana
    participant S as ServicioProduccion
    participant C as ColaGuardado
    participant M as MongoDB
    U->>V: Empezar
    V->>S: Empezar
    S->>C: lote 12 en marcha
    S->>C: almacén: quedan 1.800 kg de malta
    S-->>V: ya está en pantalla
    C->>M: lote 12 en marcha
    M--xC: sin conexión
    Note over C: espera 2 s y lo repite
    C->>M: lote 12 en marcha
    M-->>C: guardado
    C->>M: almacén
    M-->>C: guardado
```

- **La planta no espera a la base de datos.** Los cambios van a una cola que los guarda en otro hilo, de uno en uno y en orden.
- **Repetir un cambio no estropea nada.** Si la conexión se corta a mitad, no se sabe si llegó. Por eso se guarda cómo queda cada cosa («quedan 1.800 kg») y no lo que ha variado («200 kg menos»).
- **Un lote en marcha al abrir es un lote interrumpido.** Si el programa se cerró de golpe, es lo que se encuentra la próxima vez.

`ServicioProduccion` mide además el tiempo que pasa, con un máximo de un segundo cada vez: si el ordenador se suspende a mitad de un lote, al despertar sigue donde estaba.

## La base de datos

Las colecciones y los campos se llaman como en la versión 1, para que quien actualice no pierda nada.

| Colección | Qué guarda | Campos |
| --- | --- | --- |
| `Ingredientes` | Una ficha por materia prima | `Nombre`, `Cantidad`, `UmbralMinimo` |
| `Produccion` | Una ficha por lote | `BatchName`, `Status` (`Started`, `Completed` o `Interrupted`), `Producto`, `StartDate`, `EndDate`, `Botellas` |
| `BatchesBotellas` | Los lotes que siguen en el almacén de producto terminado | `BatchName`, `Botellas` |
| `Counters` | El último número de lote que se ha usado | `Name`, `Value` |

Al abrir, `RegistroMongo` pone al día lo que dejó la versión 1: marcaba todos los lotes como empezados y apuntaba las botellas en una frase, «Batch_0001: (Lager) 900 botellas ➞ 1L». Los que tienen botellas son los que acabaron. Los repetidos se dejan como están y se leen una vez.

El umbral de cada materia prima se puede cambiar en la base de datos: es donde está la marca de su nivel y por debajo de donde se pone en rojo.

## La ventana

- **Tamaño.** Todo está en tablas que se reparten el espacio, y las medidas se ajustan a la escala de Windows. La más pequeña que se admite es de 1120 × 640.
- **Los equipos** están dibujados dos veces, vacíos y llenos. Se pinta el vacío y, encima, el lleno hasta donde llega el nivel. Con dos imágenes fijas basta para que se muevan.
- **Controles propios.** Las tarjetas, los niveles y las barras se dibujan en `Controles/`, con los colores de `Tema`. Cada uno se vuelve a pintar solo si ha cambiado lo que enseña, y le dice a un lector de pantalla lo mismo con palabras.
- **El diseñador de Visual Studio** abre la ventana: su distribución está en `VentanaPrincipal.Designer.cs`, y cada cosa se llama como lo que es.
- **Los diálogos** pasan por `IDialogos`, para que las pruebas puedan contestar.

## Errores

Un fallo de MongoDB no para el programa. `ErroresMongo` lo explica con palabras corrientes, y los detalles técnicos van a `%LOCALAPPDATA%\BrewScada\errores.log`, uno por corte y no uno por intento. La dirección de la base de datos no se escribe nunca, porque puede llevar una contraseña.

Si pasa algo que nadie esperaba, el programa lo apunta, lo dice y se cierra: es mejor que seguir sin saber cómo ha quedado todo.

## Decisiones que conviene conocer

- **Sigue siendo Windows Forms.** Es lo que era, basta para una sola ventana y se puede editar con el diseñador. Lo que no depende de Windows está fuera de ella.
- **.NET 10**, con soporte hasta noviembre de 2028. El de .NET 8 acabó en noviembre de 2026.
- **QuestPDF en lugar de iTextSharp.** iTextSharp tiene licencia AGPL, que obligaría a publicar todo el programa con esa misma licencia.
- **Sin contenedor de dependencias.** `Programa` crea las piezas y las une, y se lee de arriba abajo.
- **Una sola ventana a la vez.** Dos se pisarían el almacén. Si ya está abierta, la segunda la trae al frente y se cierra.
- **Los lotes siguen llamándose `Batch_0001` en la base de datos**, aunque en pantalla ponga «Lote 0001». Cambiarlos obligaría a tocar lo que ya había.
- **El ejecutable lleva .NET dentro y comprimido.** Sin comprimir ocupa el doble y no arranca en Wine.
