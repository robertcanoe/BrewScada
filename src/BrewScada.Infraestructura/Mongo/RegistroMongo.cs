using System.Globalization;
using System.Text.RegularExpressions;
using BrewScada.Aplicacion;
using BrewScada.Dominio;
using MongoDB.Driver;

namespace BrewScada.Infraestructura.Mongo;

/// <summary>Guarda la planta en MongoDB.</summary>
public sealed partial class RegistroMongo : IRegistroPlanta, IDisposable
{
    /// <summary>El controlador espera 30 segundos a que aparezca un servidor. Para uno que suele estar en el mismo ordenador, es demasiado.</summary>
    private static readonly TimeSpan _espera = TimeSpan.FromSeconds(4);

    private static readonly UpdateOptions _crearSiNoEsta = new() { IsUpsert = true };

    private readonly MongoClient _cliente;
    private readonly IMongoCollection<DocumentoMaterial> _materiales;
    private readonly IMongoCollection<DocumentoLote> _lotes;
    private readonly IMongoCollection<DocumentoBotellas> _botellas;
    private readonly IMongoCollection<DocumentoContador> _contadores;

    /// <exception cref="InvalidDataException">La dirección no se entiende.</exception>
    public RegistroMongo(Configuracion configuracion)
    {
        var ajustes = Ajustes(configuracion.Conexion);
        ajustes.ApplicationName = "BrewScada";
        if (ajustes.ServerSelectionTimeout == MongoDefaults.ServerSelectionTimeout) ajustes.ServerSelectionTimeout = _espera;
        _cliente = new MongoClient(ajustes);

        var datos = _cliente.GetDatabase(configuracion.BaseDatos);
        _materiales = datos.GetCollection<DocumentoMaterial>(DocumentoMaterial.Coleccion);
        _lotes = datos.GetCollection<DocumentoLote>(DocumentoLote.Coleccion);
        _botellas = datos.GetCollection<DocumentoBotellas>(DocumentoBotellas.Coleccion);
        _contadores = datos.GetCollection<DocumentoContador>(DocumentoContador.Coleccion);
    }

    /// <summary>El servidor y su puerto, sin el usuario ni la contraseña.</summary>
    public string Donde => string.Join(", ", _cliente.Settings.Servers.Select(s => $"{s.Host}:{s.Port}"));

    public async Task<DatosPlanta> CargarAsync(CancellationToken cancelacion = default)
    {
        await PonerAlDiaLaVersion1Async(cancelacion);

        var materiales = await _materiales.Find(_ => true).ToListAsync(cancelacion);
        var botellas = await _botellas.Find(_ => true).ToListAsync(cancelacion);
        var contador = await _contadores.Find(c => c.Nombre == DocumentoContador.DeLotes).FirstOrDefaultAsync(cancelacion);
        var documentos = await _lotes.Find(_ => true).ToListAsync(cancelacion);

        // La versión 1 guardaba dos veces el primer lote de cada serie: se lee solo uno.
        var lotes = documentos.Select(ALote).OfType<Lote>().DistinctBy(l => l.Numero).OrderBy(l => l.Numero).ToList();
        var enAlmacen = botellas.Select(b => DocumentoLote.NumeroDe(b.Nombre)).OfType<int>().ToHashSet();
        return new DatosPlanta(AAlmacen(materiales), lotes, enAlmacen, Math.Max(contador?.Valor ?? 0, lotes.Count > 0 ? lotes[^1].Numero : 0));
    }

    public async Task GuardarLoteAsync(Lote lote, CancellationToken cancelacion = default)
    {
        var nombre = DocumentoLote.NombreDe(lote.Numero);
        var cambios = Builders<DocumentoLote>.Update
            .Set(l => l.Estado, lote.Estado switch
            {
                EstadoLote.EnMarcha => DocumentoLote.Empezado,
                EstadoLote.Terminado => DocumentoLote.Terminado,
                _ => DocumentoLote.Interrumpido,
            })
            .Set(l => l.Producto, lote.Producto)
            .Set(l => l.Inicio, lote.Inicio.UtcDateTime)
            .Set(l => l.Fin, lote.Fin?.UtcDateTime)
            .Set(l => l.Botellas, lote.Botellas);
        await _lotes.UpdateManyAsync(l => l.Nombre == nombre, cambios, _crearSiNoEsta, cancelacion);
        await _contadores.UpdateOneAsync(c => c.Nombre == DocumentoContador.DeLotes, Builders<DocumentoContador>.Update.Max(c => c.Valor, lote.Numero), _crearSiNoEsta, cancelacion);
        if (lote.Estado == EstadoLote.Terminado)
        {
            await _botellas.UpdateOneAsync(b => b.Nombre == nombre, Builders<DocumentoBotellas>.Update.Set(b => b.Botellas, lote.Botellas), _crearSiNoEsta, cancelacion);
        }
    }

    public async Task GuardarAlmacenAsync(Almacen almacen, CancellationToken cancelacion = default)
    {
        // Se guarda lo que hay, no lo que se ha gastado: así, repetirlo no descuenta dos veces.
        await _materiales.BulkWriteAsync(almacen.Existencias.Select(e =>
        {
            var nombre = e.Material.Nombre();
            var cambios = Builders<DocumentoMaterial>.Update.Set(m => m.Cantidad, e.Cantidad).Set(m => m.UmbralMinimo, e.Minimo);
            return new UpdateOneModel<DocumentoMaterial>(Builders<DocumentoMaterial>.Filter.Eq(m => m.Nombre, nombre), cambios) { IsUpsert = true };
        }), cancellationToken: cancelacion);
    }

    public Task VaciarProductoAsync(CancellationToken cancelacion = default) => _botellas.DeleteManyAsync(_ => true, cancelacion);

    public void Dispose() => _cliente.Dispose();

    /// <summary>
    /// La versión 1 dejaba todos los lotes como empezados, aunque hubieran acabado, y apuntaba las botellas en una frase. Los que tienen botellas
    /// son los que acabaron. Solo hace algo la primera vez.
    /// </summary>
    private async Task PonerAlDiaLaVersion1Async(CancellationToken cancelacion)
    {
        foreach (var antiguo in await _botellas.Find(b => b.Botellas == null).ToListAsync(cancelacion))
        {
            var frase = BotellasDeLaFrase().Match(antiguo.Frase ?? "");
            var botellas = frase.Success ? int.Parse(frase.Groups[1].ValueSpan, CultureInfo.InvariantCulture) : 0;
            await _lotes.UpdateManyAsync(l => l.Nombre == antiguo.Nombre && l.Estado == DocumentoLote.Empezado,
                Builders<DocumentoLote>.Update.Set(l => l.Estado, DocumentoLote.Terminado).Set(l => l.Botellas, botellas), cancellationToken: cancelacion);
            // Lo último: si se corta antes, la próxima vez se repite.
            await _botellas.UpdateOneAsync(b => b.Id == antiguo.Id, Builders<DocumentoBotellas>.Update.Set(b => b.Botellas, botellas), cancellationToken: cancelacion);
        }
    }

    private static MongoClientSettings Ajustes(string conexion)
    {
        try
        {
            return MongoClientSettings.FromConnectionString(conexion);
        }
        catch (Exception e) when (e is MongoConfigurationException or FormatException or ArgumentException)
        {
            // Sin el error original: repite la dirección entera, que puede llevar la contraseña, y acabaría en el diario de errores.
            throw new InvalidDataException("La dirección de MongoDB no está bien escrita.");
        }
    }

    private static Lote? ALote(DocumentoLote documento)
    {
        if (DocumentoLote.NumeroDe(documento.Nombre) is not { } numero) return null;
        var estado = documento.Estado switch
        {
            DocumentoLote.Empezado => EstadoLote.EnMarcha,
            DocumentoLote.Terminado => EstadoLote.Terminado,
            _ => EstadoLote.Interrumpido,
        };
        return new Lote(numero, documento.Producto ?? Receta.Lager.Nombre, estado, documento.Inicio, documento.Fin, documento.Botellas);
    }

    /// <summary>De lo que no hay nada guardado, el almacén está lleno.</summary>
    private static Almacen AAlmacen(List<DocumentoMaterial> documentos) => new(Almacen.Lleno.Existencias.Select(e =>
        documentos.Find(d => string.Equals(d.Nombre, e.Material.Nombre(), StringComparison.OrdinalIgnoreCase)) is { } d
            ? e with { Cantidad = Math.Max(d.Cantidad, 0), Minimo = d.UmbralMinimo }
            : e));

    [GeneratedRegex(@"(\d+) botellas")]
    private static partial Regex BotellasDeLaFrase();
}
