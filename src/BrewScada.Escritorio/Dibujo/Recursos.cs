using BrewScada.Dominio;

namespace BrewScada.Escritorio.Dibujo;

/// <summary>Los dibujos, que van dentro del propio programa.</summary>
internal static class Recursos
{
    public static Bitmap Imagen(string nombre)
    {
        using var datos = Abrir($"{nombre}.png");
        using var imagen = Image.FromStream(datos);
        // Una copia, porque la original necesita que sus datos sigan abiertos.
        return new Bitmap(imagen);
    }

    public static Bitmap Imagen(Material material) => Imagen(material.ToString().ToLowerInvariant());

    public static Icon Icono()
    {
        using var datos = Abrir("brewscada.ico");
        return new Icon(datos);
    }

    private static Stream Abrir(string nombre) => typeof(Recursos).Assembly.GetManifestResourceStream(nombre) ?? throw new FileNotFoundException("Falta un dibujo dentro del programa.", nombre);
}
