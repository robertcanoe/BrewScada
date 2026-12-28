namespace BrewScada.Dominio;

/// <summary>Lo que hay de un material.</summary>
/// <param name="Minimo">Por debajo de esta cantidad hay que avisar.</param>
/// <param name="Capacidad">Lo que cabe, que es lo que queda al reponer.</param>
public sealed record Existencia(Material Material, decimal Cantidad, decimal Minimo, decimal Capacidad)
{
    public bool EsBaja => Cantidad < Minimo;

    /// <summary>Cómo de lleno está, entre 0 y 1.</summary>
    public double Nivel => Capacidad > 0 ? (double)Math.Clamp(Cantidad / Capacidad, 0, 1) : 0;
}

/// <summary>
/// El almacén de materias primas. No cambia nunca: gastar y reponer devuelven otro. Así se puede guardar en segundo plano mientras la planta
/// sigue, sin que nadie lo modifique a la vez.
/// </summary>
public sealed class Almacen
{
    private readonly Existencia[] _existencias;

    public Almacen(IEnumerable<Existencia> existencias)
    {
        _existencias = [.. existencias.OrderBy(e => e.Material)];
        if (!_existencias.Select(e => e.Material).SequenceEqual(Enum.GetValues<Material>())) throw new ArgumentException("Tiene que haber una existencia de cada material.", nameof(existencias));
        if (_existencias.Any(e => e.Cantidad < 0)) throw new ArgumentException("No puede haber cantidades negativas.", nameof(existencias));
    }

    /// <summary>Con todo lo que cabe: materias primas para diez lotes.</summary>
    public static Almacen Lleno { get; } = new(
    [
        new(Material.Malta, 2000, 200, 2000),
        new(Material.Agua, 12000, 1200, 12000),
        new(Material.Lupulo, 30, 3, 30),
        new(Material.Levadura, 7.5m, 0.75m, 7.5m),
        new(Material.Botellas, 10000, 1000, 10000),
    ]);

    public IReadOnlyList<Existencia> Existencias => _existencias;

    public bool EstaLleno => _existencias.All(e => e.Cantidad >= e.Capacidad);

    public Existencia this[Material material] => _existencias[(int)material];

    /// <summary>Para cuántos lotes enteros llega. Manda el material que antes se acaba.</summary>
    public int LotesPosibles(Receta receta) => receta.Gastos.Where(g => g.Cantidad > 0).Select(g => (int)(this[g.Material].Cantidad / g.Cantidad)).DefaultIfEmpty(int.MaxValue).Min();

    public Almacen Gastar(IReadOnlyList<Gasto> gastos) =>
        new(_existencias.Select(e => e with { Cantidad = e.Cantidad - gastos.Where(g => g.Material == e.Material).Sum(g => g.Cantidad) }));

    /// <summary>Lo llena. Si ya había más de lo que cabe, no lo tira.</summary>
    public Almacen Reponer() => new(_existencias.Select(e => e with { Cantidad = Math.Max(e.Cantidad, e.Capacidad) }));
}
