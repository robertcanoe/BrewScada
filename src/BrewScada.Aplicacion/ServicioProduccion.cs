using BrewScada.Dominio;

namespace BrewScada.Aplicacion;

/// <summary>
/// Une la planta con lo que la rodea: le da el tiempo que pasa, lleva la lista de lotes y guarda cada cambio. La interfaz solo habla con ella.
/// </summary>
/// <remarks>Se usa desde un único hilo, el de la ventana. Lo que se guarda en segundo plano son objetos que no cambian.</remarks>
public sealed class ServicioProduccion : IDisposable
{
    /// <summary>
    /// Lo máximo que avanza la planta de una vez. Si el ordenador se suspende a mitad de un lote, al despertar sigue donde estaba en lugar de
    /// recuperar de golpe toda la noche.
    /// </summary>
    public static readonly TimeSpan AvanceMaximo = TimeSpan.FromSeconds(1);

    private readonly TimeProvider _reloj;
    private readonly ColaGuardado _cola;
    private readonly List<Lote> _lotes;
    private readonly HashSet<int> _enAlmacen;
    private IReadOnlyList<Lote>? _productoTerminado;
    private long _ultimoAvance;

    private ServicioProduccion(IRegistroPlanta registro, DatosPlanta datos, TimeProvider reloj)
    {
        _reloj = reloj;
        _ultimoAvance = reloj.GetTimestamp();
        _lotes = [.. datos.Lotes];
        _enAlmacen = [.. datos.EnAlmacen];
        _cola = new ColaGuardado(registro, reloj);
        SeGuarda = registro is not RegistroEnMemoria;
        CerrarLosQueSeQuedaronAMedias();
        Linea = new LineaProduccion(Receta, datos.Almacen, datos.UltimoNumero, _lotes.Max(l => l.Fin ?? l.Inicio as DateTimeOffset?) ?? default);
        Linea.LoteCambiado += AlCambiarLote;
        Linea.AlmacenCambiado += almacen => _cola.Anotar((registro, cancelacion) => registro.GuardarAlmacenAsync(almacen, cancelacion));
    }

    public Receta Receta { get; } = Receta.Lager;

    public LineaProduccion Linea { get; }

    /// <summary>Todos los lotes, por orden.</summary>
    public IReadOnlyList<Lote> Lotes => _lotes;

    /// <summary>Los que tienen sus botellas en el almacén, del más nuevo al más antiguo. Es la misma lista mientras no cambie nada.</summary>
    public IReadOnlyList<Lote> ProductoTerminado => _productoTerminado ??= [.. _lotes.Where(l => _enAlmacen.Contains(l.Numero)).Reverse()];

    /// <summary>Si lo que pase quedará guardado para la próxima vez.</summary>
    public bool SeGuarda { get; }

    public ColaGuardado Guardado => _cola;

    /// <summary>Abre la planta como estaba. Falla si no se puede leer lo que había guardado.</summary>
    public static async Task<ServicioProduccion> AbrirAsync(IRegistroPlanta registro, TimeProvider reloj, CancellationToken cancelacion = default) =>
        new(registro, await registro.CargarAsync(cancelacion), reloj);

    /// <summary>Abre una planta nueva que no se guarda.</summary>
    public static ServicioProduccion SinGuardar(TimeProvider reloj) => new(new RegistroEnMemoria(), DatosPlanta.Nueva, reloj);

    public void Empezar() => Linea.Empezar(_reloj.GetUtcNow());

    /// <summary>Avanza lo que ha pasado desde la última vez. Hay que llamarla a menudo, también con la línea parada.</summary>
    public void Avanzar()
    {
        var ahora = _reloj.GetTimestamp();
        var tiempo = _reloj.GetElapsedTime(_ultimoAvance, ahora);
        _ultimoAvance = ahora;
        Linea.Avanzar(tiempo < AvanceMaximo ? tiempo : AvanceMaximo);
    }

    /// <summary>Saca las botellas del almacén. Los lotes siguen en el registro.</summary>
    public void VaciarProducto()
    {
        if (_enAlmacen.Count == 0) return;
        _enAlmacen.Clear();
        _productoTerminado = null;
        _cola.Anotar((registro, cancelacion) => registro.VaciarProductoAsync(cancelacion));
    }

    /// <summary>Interrumpe el lote en marcha y espera a que todo quede guardado. Se puede volver a llamar para seguir esperando.</summary>
    /// <returns>Si no queda nada por guardar.</returns>
    public Task<bool> CerrarAsync(TimeSpan espera)
    {
        Linea.Interrumpir();
        return _cola.CerrarAsync(espera);
    }

    /// <summary>Da por perdido lo que quede sin guardar.</summary>
    public void Dispose() => _cola.Dispose();

    private void AlCambiarLote(Lote lote)
    {
        if (lote.Estado == EstadoLote.EnMarcha) _lotes.Add(lote);
        else _lotes[^1] = lote;
        if (lote.Estado == EstadoLote.Terminado) _enAlmacen.Add(lote.Numero);
        _productoTerminado = null;
        Guardar(lote);
    }

    /// <summary>Al abrir no hay ningún lote en marcha. Si uno consta así, es que el programa se cerró de golpe.</summary>
    private void CerrarLosQueSeQuedaronAMedias()
    {
        for (var i = 0; i < _lotes.Count; i++)
        {
            if (_lotes[i].Estado != EstadoLote.EnMarcha) continue;
            _lotes[i] = _lotes[i] with { Estado = EstadoLote.Interrumpido, Fin = null };
            Guardar(_lotes[i]);
        }
    }

    private void Guardar(Lote lote) => _cola.Anotar((registro, cancelacion) => registro.GuardarLoteAsync(lote, cancelacion));
}
