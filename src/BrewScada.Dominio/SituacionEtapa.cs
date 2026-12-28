namespace BrewScada.Dominio;

public enum EstadoEtapa
{
    EnEspera,
    EnMarcha,
    Terminada,
}

/// <summary>Cómo va una etapa del lote que está en la planta.</summary>
/// <param name="Avance">Entre 0 y 1.</param>
/// <param name="Inicio">Nulo si todavía no ha empezado.</param>
/// <param name="Fin">Nulo si todavía no ha terminado.</param>
public sealed record SituacionEtapa(PasoReceta Paso, EstadoEtapa Estado, double Avance, DateTimeOffset? Inicio, DateTimeOffset? Fin);
