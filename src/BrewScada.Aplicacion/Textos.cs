using System.Globalization;
using BrewScada.Dominio;

namespace BrewScada.Aplicacion;

/// <summary>Cómo se escribe cada cosa. Lo comparten la ventana y los informes, para que digan lo mismo de la misma manera.</summary>
public static class Textos
{
    /// <summary>Todo sale en español, sea cual sea el idioma de Windows.</summary>
    public static CultureInfo Cultura { get; } = CultureInfo.GetCultureInfo("es-ES");

    public static string Etapa(Etapa etapa) => etapa switch
    {
        Dominio.Etapa.Molienda => "Molienda",
        Dominio.Etapa.Coccion => "Cocción",
        Dominio.Etapa.Fermentacion => "Fermentación",
        Dominio.Etapa.Embotellado => "Embotellado",
        _ => throw new ArgumentOutOfRangeException(nameof(etapa), etapa, null),
    };

    public static string Estado(EstadoLote estado) => estado switch
    {
        EstadoLote.EnMarcha => "En marcha",
        EstadoLote.Terminado => "Terminado",
        EstadoLote.Interrumpido => "Interrumpido",
        _ => throw new ArgumentOutOfRangeException(nameof(estado), estado, null),
    };

    /// <summary>Sin decimales que sobren: «200», «0,75».</summary>
    public static string Numero(decimal numero) => numero.ToString("#,0.###", Cultura);

    public static string Cantidad(Material material, decimal cantidad) => $"{Numero(cantidad)} {material.Unidad()}";

    public static string Fecha(DateTimeOffset fecha) => fecha.ToLocalTime().ToString("dd/MM/yyyy HH:mm", Cultura);

    public static string FechaConSegundos(DateTimeOffset fecha) => fecha.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss", Cultura);

    /// <summary>«1 lote», «3 lotes».</summary>
    public static string Cuenta(int cantidad, string uno, string varios) => $"{Numero(cantidad)} {(cantidad == 1 ? uno : varios)}";
}
