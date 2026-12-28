namespace BrewScada.Dominio;

public enum EstadoLote
{
    EnMarcha,
    Terminado,

    /// <summary>Se cerró el programa antes de que acabara.</summary>
    Interrumpido,
}

/// <summary>Un lote de cerveza. Las fechas son las del reloj de la planta, que en la simulación va mucho más deprisa que el de verdad.</summary>
/// <param name="Numero">Correlativo. No se repite.</param>
/// <param name="Fin">Nulo mientras no acaba, o si no se sabe cuándo se interrumpió.</param>
/// <param name="Botellas">Las buenas, sin contar las que se pierden.</param>
public sealed record Lote(int Numero, string Producto, EstadoLote Estado, DateTimeOffset Inicio, DateTimeOffset? Fin = null, int Botellas = 0)
{
    public string Nombre => $"Lote {Numero:D4}";
}
