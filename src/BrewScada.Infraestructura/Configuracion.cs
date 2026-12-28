using System.Text.Json;

namespace BrewScada.Infraestructura;

/// <summary>Dónde está la base de datos.</summary>
public sealed record Configuracion(string Conexion, string BaseDatos)
{
    /// <summary>
    /// Manda sobre lo que ponga en el archivo. Es la manera de usar una dirección con usuario y contraseña sin dejarla escrita al lado del
    /// programa.
    /// </summary>
    public const string Variable = "BREWSCADA_MONGODB";

    public const string Archivo = "appsettings.json";

    private static readonly JsonSerializerOptions _tolerante = new() { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    /// <summary>El MongoDB que se instala en el propio ordenador, sin tocar nada.</summary>
    public static Configuracion PorDefecto { get; } = new("mongodb://localhost:27017", "BrewScada");

    /// <summary>Lee <c>appsettings.json</c> de esa carpeta. Lo que no diga se queda como viene de serie.</summary>
    /// <exception cref="InvalidDataException">El archivo no se entiende.</exception>
    public static Configuracion Leer(string carpeta, string? variable)
    {
        var ruta = Path.Combine(carpeta, Archivo);
        SeccionMongo? seccion = null;
        if (File.Exists(ruta))
        {
            try
            {
                seccion = JsonSerializer.Deserialize<Contenido>(File.ReadAllText(ruta), _tolerante)?.MongoDB;
            }
            catch (JsonException e)
            {
                throw new InvalidDataException($"{Archivo} no está bien escrito, cerca de la línea {e.LineNumber + 1}.", e);
            }
        }

        return new(OSerie(variable, OSerie(seccion?.Conexion, PorDefecto.Conexion)), OSerie(seccion?.BaseDatos, PorDefecto.BaseDatos));
    }

    private static string OSerie(string? valor, string deSerie) => string.IsNullOrWhiteSpace(valor) ? deSerie : valor.Trim();

    private sealed record Contenido(SeccionMongo? MongoDB);

    private sealed record SeccionMongo(string? Conexion, string? BaseDatos);
}
