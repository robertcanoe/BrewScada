namespace BrewScada.Dominio;

/// <summary>Las etapas por las que pasa un lote, en orden.</summary>
public enum Etapa
{
    Molienda,
    Coccion,
    Fermentacion,
    Embotellado,
}

/// <summary>Una cantidad de un material que sale del almacén.</summary>
public sealed record Gasto(Material Material, decimal Cantidad);

/// <summary>Una etapa de la receta.</summary>
/// <param name="Etapa">Cuál es.</param>
/// <param name="Duracion">Lo que dura en la planta.</param>
/// <param name="EnPantalla">Lo que tarda en la simulación.</param>
/// <param name="Gastos">Lo que sale del almacén al empezarla.</param>
public sealed record PasoReceta(Etapa Etapa, TimeSpan Duracion, TimeSpan EnPantalla, IReadOnlyList<Gasto> Gastos);

/// <summary>Cómo se hace una cerveza: qué gasta cada etapa, cuánto dura y cuánto se pierde por el camino.</summary>
public sealed class Receta
{
    /// <summary>
    /// La única que hace la planta. En pantalla, una hora son 7,5 segundos; la fermentación, que son cuatro días, se queda en 15 segundos para
    /// que un lote entero quepa en poco más de un minuto.
    /// </summary>
    public static Receta Lager { get; } = new("Lager", merma: 0.1m, traslado: TimeSpan.FromSeconds(10),
    [
        new(Etapa.Molienda, TimeSpan.FromHours(1), TimeSpan.FromSeconds(7.5), [new(Material.Malta, 200)]),
        new(Etapa.Coccion, TimeSpan.FromHours(2), TimeSpan.FromSeconds(15), [new(Material.Agua, 1200), new(Material.Lupulo, 3)]),
        new(Etapa.Fermentacion, TimeSpan.FromHours(96), TimeSpan.FromSeconds(15), [new(Material.Levadura, 0.75m)]),
        new(Etapa.Embotellado, TimeSpan.FromHours(4), TimeSpan.FromSeconds(30), [new(Material.Botellas, 1000)]),
    ]);

    public Receta(string nombre, decimal merma, TimeSpan traslado, IReadOnlyList<PasoReceta> pasos)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);
        ArgumentOutOfRangeException.ThrowIfNegative(merma);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(merma, 1);
        ArgumentOutOfRangeException.ThrowIfZero(pasos.Count, nameof(pasos));
        if (pasos.Any(p => p.Duracion <= TimeSpan.Zero || p.EnPantalla <= TimeSpan.Zero)) throw new ArgumentException("Cada etapa tiene que durar algo.", nameof(pasos));

        Nombre = nombre;
        Merma = merma;
        Traslado = traslado;
        Pasos = pasos;
        Duracion = pasos.Aggregate(TimeSpan.Zero, (suma, paso) => suma + paso.Duracion);
        EnPantalla = pasos.Aggregate(traslado, (suma, paso) => suma + paso.EnPantalla);
        Gastos = [.. pasos.SelectMany(p => p.Gastos).GroupBy(g => g.Material, (material, gastos) => new Gasto(material, gastos.Sum(g => g.Cantidad)))];
    }

    public string Nombre { get; }

    /// <summary>La parte que se pierde en cada etapa, entre 0 y 1.</summary>
    public decimal Merma { get; }

    public IReadOnlyList<PasoReceta> Pasos { get; }

    /// <summary>Lo que tardan en pantalla las botellas en llegar al almacén. El siguiente lote no empieza hasta entonces.</summary>
    public TimeSpan Traslado { get; }

    /// <summary>Lo que dura un lote en la planta.</summary>
    public TimeSpan Duracion { get; }

    /// <summary>Lo que tarda un lote en la simulación, contando el traslado.</summary>
    public TimeSpan EnPantalla { get; }

    /// <summary>Lo que gasta un lote entero.</summary>
    public IReadOnlyList<Gasto> Gastos { get; }

    /// <summary>Las botellas buenas que salen de cada lote.</summary>
    public int Botellas => (int)Aprovechado(GastoDe(Material.Botellas));

    public decimal GastoDe(Material material) => Gastos.FirstOrDefault(g => g.Material == material)?.Cantidad ?? 0;

    /// <summary>Lo que queda de una cantidad después de la merma.</summary>
    public decimal Aprovechado(decimal cantidad) => cantidad * (1 - Merma);
}
