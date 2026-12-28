using System.Threading.Channels;

namespace BrewScada.Aplicacion;

/// <summary>
/// Guarda los cambios en segundo plano, de uno en uno y en orden, para que la planta no se pare a esperar a la base de datos. Si uno falla, lo
/// repite hasta que entra: mientras no haya conexión se van juntando, y al volver se guardan todos.
/// </summary>
public sealed class ColaGuardado : IDisposable
{
    /// <summary>Lo que se espera antes de volver a intentarlo.</summary>
    public static readonly TimeSpan Espera = TimeSpan.FromSeconds(2);

    private readonly Channel<Func<IRegistroPlanta, CancellationToken, Task>> _cambios = Channel.CreateUnbounded<Func<IRegistroPlanta, CancellationToken, Task>>(new() { SingleReader = true });
    private readonly CancellationTokenSource _abandono = new();
    private readonly CancellationToken _abandonada;
    private readonly IRegistroPlanta _registro;
    private readonly TimeProvider _reloj;
    private readonly Task _trabajo;
    private int _pendientes;
    private volatile Exception? _error;

    public ColaGuardado(IRegistroPlanta registro, TimeProvider reloj)
    {
        _registro = registro;
        _reloj = reloj;
        _abandonada = _abandono.Token;
        _trabajo = Task.Run(GuardarAsync);
    }

    /// <summary>Ha empezado a fallar. Llega desde otro hilo, y una sola vez por corte.</summary>
    public event Action<Exception>? Fallo;

    /// <summary>Los cambios que todavía no están guardados.</summary>
    public int Pendientes => Volatile.Read(ref _pendientes);

    /// <summary>Por qué no se está pudiendo guardar. Nulo si va bien.</summary>
    public Exception? Error => _error;

    public void Anotar(Func<IRegistroPlanta, CancellationToken, Task> cambio)
    {
        Interlocked.Increment(ref _pendientes);
        if (!_cambios.Writer.TryWrite(cambio)) throw new InvalidOperationException("La cola ya está cerrada.");
    }

    /// <summary>No admite más cambios y espera a que se guarden los que quedan. Se puede volver a llamar para seguir esperando.</summary>
    /// <returns>Si se han guardado todos.</returns>
    public async Task<bool> CerrarAsync(TimeSpan espera)
    {
        _cambios.Writer.TryComplete();
        try
        {
            await _trabajo.WaitAsync(espera, _reloj);
            return Pendientes == 0;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    /// <summary>Da por perdido lo que quede sin guardar.</summary>
    public void Dispose()
    {
        if (_abandonada.IsCancellationRequested) return;
        _cambios.Writer.TryComplete();
        _abandono.Cancel();
        _abandono.Dispose();
    }

    private async Task GuardarAsync()
    {
        try
        {
            await foreach (var cambio in _cambios.Reader.ReadAllAsync(_abandonada))
            {
                while (!await IntentarAsync(cambio)) await Task.Delay(Espera, _reloj, _abandonada);
                Interlocked.Decrement(ref _pendientes);
            }
        }
        catch (OperationCanceledException) when (_abandonada.IsCancellationRequested)
        {
            // Se ha cerrado el programa sin esperar más.
        }
    }

    private async Task<bool> IntentarAsync(Func<IRegistroPlanta, CancellationToken, Task> cambio)
    {
        try
        {
            await cambio(_registro, _abandonada);
            _error = null;
            return true;
        }
        catch (Exception e) when (!_abandonada.IsCancellationRequested)
        {
            var empieza = _error is null;
            _error = e;
            if (empieza) Fallo?.Invoke(e);
            return false;
        }
    }
}
