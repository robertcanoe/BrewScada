using BrewScada.Infraestructura.Mongo;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace BrewScada.Infraestructura.Pruebas;

/// <summary>Una base de datos vacía en un MongoDB de verdad, que se borra al acabar cada prueba.</summary>
/// <remarks>Su dirección se pone en la variable <see cref="Variable"/>. Sin ella, estas pruebas se saltan.</remarks>
public sealed class BaseDePruebas : IDisposable
{
    public const string Variable = "BREWSCADA_PRUEBAS_MONGODB";

    private readonly string _nombre = $"brewscada_pruebas_{Guid.NewGuid():N}";
    private readonly MongoClient _cliente;

    public BaseDePruebas()
    {
        var conexion = Environment.GetEnvironmentVariable(Variable);
        Assert.SkipWhen(string.IsNullOrEmpty(conexion), $"No hay un MongoDB para probar: pon su dirección en {Variable}.");
        Configuracion = new(conexion!, _nombre);
        _cliente = new(conexion);
        Registro = new(Configuracion);
    }

    public Configuracion Configuracion { get; }

    public RegistroMongo Registro { get; }

    public IMongoCollection<BsonDocument> this[string coleccion] => _cliente.GetDatabase(_nombre).GetCollection<BsonDocument>(coleccion);

    /// <summary>Deja la base de datos como la dejaba la versión 1.</summary>
    public async Task PonerDatosDeLaVersion1(CancellationToken cancelacion)
    {
        foreach (var coleccion in (string[])["Produccion", "Counters", "Ingredientes", "BatchesBotellas"])
        {
            using var lector = new StreamReader(typeof(BaseDePruebas).Assembly.GetManifestResourceStream(coleccion)!);
            var documentos = BsonSerializer.Deserialize<BsonArray>(await lector.ReadToEndAsync(cancelacion));
            await this[coleccion].InsertManyAsync(documentos.Select(d => d.AsBsonDocument), cancellationToken: cancelacion);
        }
    }

    public void Dispose()
    {
        Registro?.Dispose();
        _cliente?.DropDatabase(_nombre);
        _cliente?.Dispose();
    }
}
