using System.Globalization;

namespace BrewScada.Infraestructura;

/// <summary>Un archivo de texto con los fallos y sus detalles técnicos, que en pantalla no salen.</summary>
public sealed class DiarioErrores(string ruta, TimeProvider reloj)
{
    /// <summary>Al pasar de aquí se empieza otro, y se guarda solo el anterior.</summary>
    private const long TamanoMaximo = 1_000_000;

    private readonly Lock _candado = new();

    public string Ruta => ruta;

    /// <summary>El de este usuario, en su carpeta de datos de programa.</summary>
    public static DiarioErrores DelUsuario() =>
        new(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BrewScada", "errores.log"), TimeProvider.System);

    /// <summary>Apunta un fallo. Si no puede, lo deja pasar: no va a estropear el programa por no poder contar qué ha pasado.</summary>
    public void Anotar(string donde, Exception error)
    {
        try
        {
            lock (_candado)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
                if (new FileInfo(ruta) is { Exists: true, Length: > TamanoMaximo }) File.Move(ruta, ruta + ".anterior", overwrite: true);
                File.AppendAllText(ruta, string.Create(CultureInfo.InvariantCulture, $"{reloj.GetLocalNow():yyyy-MM-dd HH:mm:ss zzz} · {donde}\n{error}\n\n"));
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }
}
