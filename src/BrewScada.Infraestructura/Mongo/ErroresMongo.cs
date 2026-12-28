using MongoDB.Driver;

namespace BrewScada.Infraestructura.Mongo;

/// <summary>Dice con palabras corrientes por qué no se puede usar la base de datos.</summary>
public static class ErroresMongo
{
    private const int SinPermiso = 13;

    public static string Explicar(Exception error) => error switch
    {
        InvalidDataException => error.Message,
        MongoConfigurationException or FormatException or ArgumentException => "La dirección de MongoDB no está bien escrita.",
        MongoAuthenticationException => "MongoDB no acepta el usuario o la contraseña.",
        MongoCommandException { Code: SinPermiso } => "Ese usuario de MongoDB no tiene permiso para usar la base de datos.",
        TimeoutException => "MongoDB no responde. ¿Está instalado y en marcha?",
        MongoConnectionException => "Se ha cortado la conexión con MongoDB.",
        _ => $"MongoDB ha dado un error: {error.Message}",
    };
}
