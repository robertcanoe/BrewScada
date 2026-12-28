using BrewScada.Dominio;

namespace BrewScada.Aplicacion;

/// <summary>Donde queda guardado lo que pasa en la planta.</summary>
/// <remarks>
/// Guardar dos veces lo mismo tiene que dejarlo igual que guardarlo una. Si se corta la conexión a mitad no se sabe si el cambio llegó, y
/// <see cref="ColaGuardado"/> lo repite.
/// </remarks>
public interface IRegistroPlanta
{
    /// <summary>En qué sitio, para enseñarlo en pantalla. Vacío si no se guarda en ninguno.</summary>
    string Donde { get; }

    Task<DatosPlanta> CargarAsync(CancellationToken cancelacion = default);

    /// <summary>Guarda cómo está un lote. Si ha terminado, sus botellas entran en el almacén de producto terminado.</summary>
    Task GuardarLoteAsync(Lote lote, CancellationToken cancelacion = default);

    Task GuardarAlmacenAsync(Almacen almacen, CancellationToken cancelacion = default);

    /// <summary>Saca todas las botellas del almacén de producto terminado. Los lotes siguen en el registro.</summary>
    Task VaciarProductoAsync(CancellationToken cancelacion = default);
}

/// <summary>Lo que había guardado al abrir el programa.</summary>
/// <param name="Lotes">Todos los que se han hecho, por orden.</param>
/// <param name="EnAlmacen">Los números de los que todavía tienen sus botellas en el almacén.</param>
/// <param name="UltimoNumero">El último que se ha usado, aunque ese lote ya no esté.</param>
public sealed record DatosPlanta(Almacen Almacen, IReadOnlyList<Lote> Lotes, IReadOnlySet<int> EnAlmacen, int UltimoNumero)
{
    /// <summary>Una planta que se abre por primera vez.</summary>
    public static DatosPlanta Nueva { get; } = new(Almacen.Lleno, [], new HashSet<int>(), 0);
}
