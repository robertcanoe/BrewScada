using BrewScada.Dominio;

namespace BrewScada.Aplicacion;

/// <summary>Qué está pasando en la planta, dicho en tres frases.</summary>
/// <param name="Estado">En dos palabras.</param>
/// <param name="Detalle">Con qué lote está, o en qué se quedó.</param>
/// <param name="Materiales">Para cuánto llega el almacén.</param>
public sealed record Situacion(string Estado, string Detalle, string Materiales)
{
    public static Situacion De(ServicioProduccion servicio)
    {
        var linea = servicio.Linea;
        var (estado, detalle) = (linea.Estado, linea.Motivo) switch
        {
            (EstadoLinea.EnMarcha, _) => ("En marcha", DondeVa(linea)),
            (EstadoLinea.EnPausa, _) => ("En pausa", DondeVa(linea)),
            (_, MotivoParada.SerieCompleta) => ("Serie terminada", $"{Textos.Cuenta(linea.LotesHechos, "lote", "lotes")} y {Textos.Numero(linea.LotesHechos * servicio.Receta.Botellas)} botellas"),
            (_, MotivoParada.Pedida) => ("Parada", $"{linea.Lote!.Nombre} terminado"),
            (_, MotivoParada.FaltaMaterial) => ("Parada", "Se han acabado las materias primas"),
            _ => ("Parada", linea.PuedeEmpezar ? "Lista para empezar" : "Faltan materias primas"),
        };
        var posibles = linea.Almacen.LotesPosibles(servicio.Receta);
        return new(estado, detalle, posibles > 0 ? $"Hay para {Textos.Cuenta(posibles, "lote", "lotes")}" : "No llega para otro lote");
    }

    private static string DondeVa(LineaProduccion linea) =>
        $"{linea.Lote!.Nombre} · {(linea.EnTraslado ? "Al almacén" : Textos.Etapa(linea.Etapas.First(e => e.Estado == EstadoEtapa.EnMarcha).Paso.Etapa))}";
}
