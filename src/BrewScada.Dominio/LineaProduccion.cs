namespace BrewScada.Dominio;

public enum EstadoLinea
{
    Parada,
    EnMarcha,
    EnPausa,
}

/// <summary>Por qué se paró la línea la última vez.</summary>
public enum MotivoParada
{
    /// <summary>Todavía no ha hecho nada.</summary>
    Ninguno,

    /// <summary>Ha hecho todos los lotes de la serie.</summary>
    SerieCompleta,

    /// <summary>Se pidió terminar el lote que estaba en marcha.</summary>
    Pedida,

    /// <summary>No llegan las materias primas para otro lote.</summary>
    FaltaMaterial,
}

/// <summary>
/// La planta: hace lotes de uno en uno, hasta diez seguidos, y gasta del almacén lo que pide cada etapa.
/// </summary>
/// <remarks>
/// No tiene reloj ni temporizadores. El tiempo se lo da quien la usa, con <see cref="Avanzar"/>, y el resultado es el mismo a pasos cortos que
/// de golpe. Por eso una pausa es no darle tiempo, terminar un lote es darle todo el que le falta, y las pruebas hacen diez lotes en un instante.
/// </remarks>
public sealed class LineaProduccion
{
    public const int LotesPorSerie = 10;

    private readonly Receta _receta;
    private int _ultimoNumero;
    private DateTimeOffset _libreDesde;

    /// <summary>La etapa en la que está. Detrás de la última va el traslado de las botellas al almacén.</summary>
    private int _paso;

    /// <summary>Lo que lleva en esa etapa, en tiempo de pantalla.</summary>
    private TimeSpan _transcurrido;

    /// <param name="receta">La cerveza que hace.</param>
    /// <param name="almacen">Con lo que empieza.</param>
    /// <param name="ultimoNumero">El del último lote que se hizo.</param>
    /// <param name="libreDesde">Cuándo acabó el último lote, según el reloj de la planta.</param>
    public LineaProduccion(Receta receta, Almacen almacen, int ultimoNumero = 0, DateTimeOffset libreDesde = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ultimoNumero);
        _receta = receta;
        _ultimoNumero = ultimoNumero;
        _libreDesde = libreDesde;
        Almacen = almacen;
    }

    /// <summary>Un lote ha empezado, ha terminado o se ha interrumpido.</summary>
    public event Action<Lote>? LoteCambiado;

    public event Action<Almacen>? AlmacenCambiado;

    public EstadoLinea Estado { get; private set; }

    public MotivoParada Motivo { get; private set; }

    public Almacen Almacen { get; private set; }

    /// <summary>El que está en la planta o, si está parada, el último que ha pasado por ella.</summary>
    public Lote? Lote { get; private set; }

    /// <summary>Los lotes terminados de la serie en marcha o de la última.</summary>
    public int LotesHechos { get; private set; }

    public bool PuedeEmpezar => Estado == EstadoLinea.Parada && Almacen.LotesPosibles(_receta) > 0;

    /// <summary>Las botellas ya están llenas y van camino del almacén.</summary>
    public bool EnTraslado => Estado != EstadoLinea.Parada && _paso == _receta.Pasos.Count;

    /// <summary>Lo que lleva hecho del lote, entre 0 y 1.</summary>
    public double Avance => Lote?.Estado switch
    {
        null => 0,
        EstadoLote.Terminado => 1,
        _ => (_receta.Pasos.Take(_paso).Aggregate(TimeSpan.Zero, (suma, paso) => suma + paso.EnPantalla) + _transcurrido) / _receta.EnPantalla,
    };

    /// <summary>Qué hora es en la planta. Nulo si todavía no ha hecho ningún lote.</summary>
    public DateTimeOffset? Reloj => Lote is null ? null : _paso < _receta.Pasos.Count ? InicioDelPaso(_paso) + AvanceDelPaso * _receta.Pasos[_paso].Duracion : InicioDelPaso(_paso);

    /// <summary>Cómo va cada etapa del lote que hay en <see cref="Lote"/>.</summary>
    public IReadOnlyList<SituacionEtapa> Etapas => [.. _receta.Pasos.Select((paso, i) =>
        Lote is null || i > _paso ? new SituacionEtapa(paso, EstadoEtapa.EnEspera, 0, null, null)
        : i == _paso ? new SituacionEtapa(paso, EstadoEtapa.EnMarcha, AvanceDelPaso, InicioDelPaso(i), null)
        : new SituacionEtapa(paso, EstadoEtapa.Terminada, 1, InicioDelPaso(i), InicioDelPaso(i + 1)))];

    private double AvanceDelPaso => _transcurrido / _receta.Pasos[_paso].EnPantalla;

    private TimeSpan DuracionDelPaso => _paso < _receta.Pasos.Count ? _receta.Pasos[_paso].EnPantalla : _receta.Traslado;

    /// <summary>Empieza una serie de lotes. Si no puede, no hace nada.</summary>
    public void Empezar(DateTimeOffset ahora)
    {
        if (!PuedeEmpezar) return;
        LotesHechos = 0;
        Motivo = MotivoParada.Ninguno;
        Estado = EstadoLinea.EnMarcha;
        // El reloj de la planta va por delante del de verdad y no vuelve atrás: no puede empezar un lote antes de que acabe el anterior.
        EmpezarLote(ahora > _libreDesde ? ahora : _libreDesde);
    }

    public void Pausar()
    {
        if (Estado == EstadoLinea.EnMarcha) Estado = EstadoLinea.EnPausa;
    }

    public void Continuar()
    {
        if (Estado == EstadoLinea.EnPausa) Estado = EstadoLinea.EnMarcha;
    }

    /// <summary>Completa de golpe el lote que está en marcha y para la línea. Gasta y produce lo mismo que si hubiera seguido a su ritmo.</summary>
    public void TerminarLote()
    {
        if (Estado == EstadoLinea.Parada) return;
        while (_paso < _receta.Pasos.Count) SiguientePaso();
        CerrarLote();
        Parar(MotivoParada.Pedida);
    }

    /// <summary>Deja a medias el lote que está en marcha. Lo que ya ha gastado no vuelve al almacén.</summary>
    public void Interrumpir()
    {
        if (Estado == EstadoLinea.Parada) return;
        Lote = Lote! with { Estado = EstadoLote.Interrumpido, Fin = Reloj };
        _libreDesde = Lote.Fin!.Value;
        Estado = EstadoLinea.Parada;
        LoteCambiado?.Invoke(Lote);
    }

    public void Reponer()
    {
        if (!Almacen.EstaLleno) CambiarAlmacen(Almacen.Reponer());
    }

    /// <summary>Deja pasar tiempo de pantalla. Parada o en pausa, no hace nada.</summary>
    public void Avanzar(TimeSpan tiempo)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(tiempo, TimeSpan.Zero);
        while (Estado == EstadoLinea.EnMarcha)
        {
            var falta = DuracionDelPaso - _transcurrido;
            if (tiempo < falta)
            {
                _transcurrido += tiempo;
                return;
            }

            tiempo -= falta;
            if (_paso < _receta.Pasos.Count) SiguientePaso();
            else SiguienteLote();
        }
    }

    private void EmpezarLote(DateTimeOffset inicio)
    {
        Lote = new Lote(++_ultimoNumero, _receta.Nombre, EstadoLote.EnMarcha, inicio);
        _paso = 0;
        _transcurrido = TimeSpan.Zero;
        LoteCambiado?.Invoke(Lote);
        CambiarAlmacen(Almacen.Gastar(_receta.Pasos[0].Gastos));
    }

    private void SiguientePaso()
    {
        _paso++;
        _transcurrido = TimeSpan.Zero;
        if (_paso < _receta.Pasos.Count) CambiarAlmacen(Almacen.Gastar(_receta.Pasos[_paso].Gastos));
    }

    private void CerrarLote()
    {
        Lote = Lote! with { Estado = EstadoLote.Terminado, Fin = Lote.Inicio + _receta.Duracion, Botellas = _receta.Botellas };
        _libreDesde = Lote.Fin!.Value;
        LotesHechos++;
        LoteCambiado?.Invoke(Lote);
    }

    private void SiguienteLote()
    {
        CerrarLote();
        if (LotesHechos == LotesPorSerie) Parar(MotivoParada.SerieCompleta);
        else if (Almacen.LotesPosibles(_receta) == 0) Parar(MotivoParada.FaltaMaterial);
        else EmpezarLote(_libreDesde);
    }

    private void Parar(MotivoParada motivo)
    {
        Estado = EstadoLinea.Parada;
        Motivo = motivo;
    }

    private void CambiarAlmacen(Almacen almacen)
    {
        Almacen = almacen;
        AlmacenCambiado?.Invoke(almacen);
    }

    private DateTimeOffset InicioDelPaso(int paso) => _receta.Pasos.Take(paso).Aggregate(Lote!.Inicio, (hora, p) => hora + p.Duracion);
}
