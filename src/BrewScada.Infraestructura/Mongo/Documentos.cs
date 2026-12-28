using System.Globalization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BrewScada.Infraestructura.Mongo;

// Las colecciones y los campos se llaman como en la versión 1, para que quien actualice no pierda nada. Los que son nuevos admiten que falten.

[BsonIgnoreExtraElements]
internal sealed class DocumentoMaterial
{
    public const string Coleccion = "Ingredientes";

    [BsonId]
    public ObjectId Id { get; set; }

    public string Nombre { get; set; } = "";

    public decimal Cantidad { get; set; }

    public decimal UmbralMinimo { get; set; }
}

[BsonIgnoreExtraElements]
internal sealed class DocumentoLote
{
    public const string Coleccion = "Produccion";
    public const string Empezado = "Started";
    public const string Terminado = "Completed";
    public const string Interrumpido = "Interrupted";

    private const string Prefijo = "Batch_";

    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("BatchName")]
    public string Nombre { get; set; } = "";

    [BsonElement("Status")]
    public string Estado { get; set; } = "";

    [BsonElement("StartDate")]
    public DateTime Inicio { get; set; }

    [BsonElement("EndDate")]
    public DateTime? Fin { get; set; }

    /// <summary>No existe en la versión 1.</summary>
    public string? Producto { get; set; }

    /// <summary>No existe en la versión 1.</summary>
    public int Botellas { get; set; }

    public static string NombreDe(int numero) => string.Create(CultureInfo.InvariantCulture, $"{Prefijo}{numero:D4}");

    /// <summary>El número de un lote por su nombre. Nulo si no es de los que pone el programa.</summary>
    public static int? NumeroDe(string nombre) =>
        nombre.StartsWith(Prefijo, StringComparison.Ordinal) && int.TryParse(nombre.AsSpan(Prefijo.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var numero) ? numero : null;
}

/// <summary>Un lote que tiene sus botellas en el almacén de producto terminado.</summary>
[BsonIgnoreExtraElements]
internal sealed class DocumentoBotellas
{
    public const string Coleccion = "BatchesBotellas";

    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("BatchName")]
    public string Nombre { get; set; } = "";

    /// <summary>Nulo en lo que guardó la versión 1.</summary>
    public int? Botellas { get; set; }

    /// <summary>La versión 1 apuntaba aquí las botellas, en una frase: «Batch_0001: (Lager) 900 botellas ➞ 1L».</summary>
    [BsonElement("CantidadBotellas")]
    [BsonIgnoreIfNull]
    public string? Frase { get; set; }
}

[BsonIgnoreExtraElements]
internal sealed class DocumentoContador
{
    public const string Coleccion = "Counters";
    public const string DeLotes = "BatchNumber";

    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("Name")]
    public string Nombre { get; set; } = "";

    [BsonElement("Value")]
    public int Valor { get; set; }
}
