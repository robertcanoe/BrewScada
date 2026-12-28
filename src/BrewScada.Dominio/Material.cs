namespace BrewScada.Dominio;

/// <summary>Las materias primas, en el orden en que las gasta un lote.</summary>
public enum Material
{
    Malta,
    Agua,
    Lupulo,
    Levadura,
    Botellas,
}

public static class Materiales
{
    public static string Nombre(this Material material) => material switch
    {
        Material.Malta => "Malta",
        Material.Agua => "Agua",
        Material.Lupulo => "Lúpulo",
        Material.Levadura => "Levadura",
        Material.Botellas => "Botellas",
        _ => throw new ArgumentOutOfRangeException(nameof(material), material, null),
    };

    public static string Unidad(this Material material) => material switch
    {
        Material.Agua => "L",
        Material.Botellas => "uds.",
        _ => "kg",
    };
}
