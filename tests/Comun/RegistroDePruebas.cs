using System.Collections.Concurrent;
using BrewScada.Aplicacion;
using BrewScada.Dominio;

namespace BrewScada.Pruebas;

/// <summary>Una base de datos de mentira que apunta lo que le mandan guardar y se puede desconectar.</summary>
internal sealed class RegistroDePruebas(DatosPlanta? datos = null) : IRegistroPlanta
{
    private readonly ConcurrentQueue<string> _guardado = new();
    private volatile bool _conectada = true;
    private volatile bool _pierdeLaRespuesta;
    private int _intentos;

    public string Donde => "localhost:27017";

    public bool Conectada { get => _conectada; set => _conectada = value; }

    /// <summary>Guarda el cambio, pero la conexión se corta antes de contestar.</summary>
    public bool PierdeLaRespuesta { get => _pierdeLaRespuesta; set => _pierdeLaRespuesta = value; }

    public int Intentos => Volatile.Read(ref _intentos);

    public IReadOnlyList<string> Guardado => [.. _guardado];

    public Task<DatosPlanta> CargarAsync(CancellationToken cancelacion = default) =>
        Conectada ? Task.FromResult(datos ?? DatosPlanta.Nueva) : Task.FromException<DatosPlanta>(new TimeoutException("Sin conexión"));

    public Task GuardarLoteAsync(Lote lote, CancellationToken cancelacion = default) => Guardar($"{lote.Numero} {lote.Estado}");

    public Task GuardarAlmacenAsync(Almacen almacen, CancellationToken cancelacion = default) => Guardar($"malta {almacen[Material.Malta].Cantidad:0}, botellas {almacen[Material.Botellas].Cantidad:0}");

    public Task VaciarProductoAsync(CancellationToken cancelacion = default) => Guardar("vaciar");

    private Task Guardar(string que)
    {
        Interlocked.Increment(ref _intentos);
        if (!Conectada) return Task.FromException(new TimeoutException("Sin conexión"));
        _guardado.Enqueue(que);
        return PierdeLaRespuesta ? Task.FromException(new IOException("Se ha cortado")) : Task.CompletedTask;
    }
}
