using BrewScada.Dominio;
using Microsoft.Extensions.Time.Testing;

namespace BrewScada.Aplicacion.Pruebas;

public sealed class ServicioProduccionPruebas : IDisposable
{
    private static readonly DateTimeOffset _ahora = new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
    private readonly FakeTimeProvider _reloj = new(_ahora);
    private readonly List<ServicioProduccion> _abiertos = [];

    public void Dispose() => _abiertos.ForEach(s => s.Dispose());

    [Fact]
    public async Task La_primera_vez_el_almacen_esta_lleno_y_no_hay_lotes()
    {
        var servicio = await Abrir(new());
        Assert.True(servicio.Linea.Almacen.EstaLleno);
        Assert.True(servicio.SeGuarda);
        Assert.Empty(servicio.Lotes);
        Assert.Empty(servicio.ProductoTerminado);
    }

    [Fact]
    public async Task Guarda_cada_cambio_en_el_orden_en_que_pasa()
    {
        var registro = new RegistroDePruebas();
        var servicio = await Abrir(registro);
        servicio.Empezar();
        servicio.Linea.TerminarLote();
        await Hasta(() => servicio.Guardado.Pendientes == 0);
        Assert.Equal(["1 EnMarcha", "malta 1800, botellas 10000", "malta 1800, botellas 10000", "malta 1800, botellas 10000", "malta 1800, botellas 9000", "1 Terminado"], registro.Guardado);
    }

    [Fact]
    public async Task Sigue_donde_se_quedo()
    {
        var lotes = new Lote[] { new(7, "Lager", EstadoLote.Terminado, _ahora.AddDays(1), _ahora.AddDays(5), 900), new(8, "Lager", EstadoLote.Terminado, _ahora.AddDays(5), _ahora.AddDays(9), 900) };
        var servicio = await Abrir(new(new(Almacen.Lleno.Gastar([new(Material.Malta, 600)]), lotes, new HashSet<int> { 8 }, 11)));
        Assert.Equal([8], servicio.ProductoTerminado.Select(l => l.Numero));

        servicio.Empezar();
        Assert.Equal((12, _ahora.AddDays(9)), (servicio.Linea.Lote!.Numero, servicio.Linea.Lote.Inicio));
        Assert.Equal(1200, servicio.Linea.Almacen[Material.Malta].Cantidad);

        servicio.Linea.TerminarLote();
        Assert.Equal([7, 8, 12], servicio.Lotes.Select(l => l.Numero));
        Assert.Equal([12, 8], servicio.ProductoTerminado.Select(l => l.Numero));
    }

    [Fact]
    public async Task Un_lote_que_se_quedo_en_marcha_al_cerrarse_de_golpe_consta_como_interrumpido()
    {
        var registro = new RegistroDePruebas(new(Almacen.Lleno, [new(3, "Lager", EstadoLote.EnMarcha, _ahora, _ahora.AddHours(103))], new HashSet<int>(), 3));
        var servicio = await Abrir(registro);
        Assert.Equal((EstadoLote.Interrumpido, null), (servicio.Lotes[0].Estado, servicio.Lotes[0].Fin));
        await Hasta(() => servicio.Guardado.Pendientes == 0);
        Assert.Equal(["3 Interrumpido"], registro.Guardado);
    }

    [Fact]
    public async Task Si_no_puede_leer_lo_guardado_no_se_abre()
    {
        await Assert.ThrowsAsync<TimeoutException>(() => Abrir(new() { Conectada = false }));
    }

    [Fact]
    public async Task Sin_conexion_la_planta_sigue_y_al_volver_se_guarda_todo_en_orden()
    {
        var registro = new RegistroDePruebas();
        var servicio = await Abrir(registro);
        var fallos = 0;
        servicio.Guardado.Fallo += _ => Interlocked.Increment(ref fallos);

        registro.Conectada = false;
        servicio.Empezar();
        servicio.Linea.TerminarLote();
        servicio.Empezar();
        await Hasta(() => Esperar(registro.Intentos >= 3));
        Assert.Empty(registro.Guardado);
        Assert.Equal(8, servicio.Guardado.Pendientes);
        Assert.IsType<TimeoutException>(servicio.Guardado.Error);
        Assert.Equal(1, fallos);

        registro.Conectada = true;
        await Hasta(() => Esperar(servicio.Guardado.Pendientes == 0));
        Assert.Null(servicio.Guardado.Error);
        Assert.Equal(["1 EnMarcha", "1 Terminado", "2 EnMarcha"], registro.Guardado.Where(g => !g.StartsWith("malta", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task Si_no_sabe_si_un_cambio_llego_lo_repite_sin_saltarse_el_siguiente()
    {
        var registro = new RegistroDePruebas { PierdeLaRespuesta = true };
        var servicio = await Abrir(registro);
        servicio.Empezar();
        await Hasta(() => registro.Guardado.Count > 0);
        registro.PierdeLaRespuesta = false;
        await Hasta(() => Esperar(servicio.Guardado.Pendientes == 0));
        Assert.Equal(["1 EnMarcha", "malta 1800, botellas 10000"], registro.Guardado.Distinct());
    }

    [Fact]
    public async Task Avanza_lo_que_ha_pasado_de_verdad()
    {
        var servicio = await Abrir(new());
        servicio.Empezar();
        for (var i = 0; i < 150; i++)
        {
            _reloj.Advance(TimeSpan.FromMilliseconds(50));
            servicio.Avanzar();
        }

        Assert.Equal(EstadoEtapa.EnMarcha, servicio.Linea.Etapas[1].Estado);
        Assert.Equal(0, servicio.Linea.Etapas[1].Avance);
    }

    [Fact]
    public async Task Si_el_ordenador_se_suspende_no_recupera_la_noche_de_golpe()
    {
        var servicio = await Abrir(new());
        servicio.Empezar();
        _reloj.Advance(TimeSpan.FromHours(8));
        servicio.Avanzar();
        Assert.Equal(1, servicio.Linea.Lote!.Numero);
        Assert.Equal(1 / 7.5, servicio.Linea.Etapas[0].Avance, 6);
    }

    /// <summary>El tiempo que la línea lleva parada no cuenta para el lote que empieza después.</summary>
    [Fact]
    public async Task El_tiempo_que_estuvo_parada_no_se_le_suma_al_lote()
    {
        var servicio = await Abrir(new());
        _reloj.Advance(TimeSpan.FromSeconds(0.9));
        servicio.Avanzar();
        servicio.Empezar();
        servicio.Avanzar();
        Assert.Equal(0, servicio.Linea.Avance);
    }

    [Fact]
    public async Task Vaciar_saca_las_botellas_pero_los_lotes_siguen_en_el_registro()
    {
        var registro = new RegistroDePruebas();
        var servicio = await Abrir(registro);
        servicio.Empezar();
        servicio.Linea.TerminarLote();
        servicio.VaciarProducto();
        servicio.VaciarProducto();
        Assert.Empty(servicio.ProductoTerminado);
        Assert.Single(servicio.Lotes);
        await Hasta(() => servicio.Guardado.Pendientes == 0);
        Assert.Single(registro.Guardado, "vaciar");
    }

    [Fact]
    public async Task Al_cerrar_interrumpe_el_lote_y_espera_a_que_todo_este_guardado()
    {
        var registro = new RegistroDePruebas();
        var servicio = await Abrir(registro);
        servicio.Empezar();
        Assert.True(await servicio.CerrarAsync(TimeSpan.FromSeconds(5)));
        Assert.Equal("1 Interrumpido", registro.Guardado[^1]);
    }

    [Fact]
    public async Task Al_cerrar_sin_conexion_dice_que_queda_algo_por_guardar_y_se_puede_seguir_esperando()
    {
        var registro = new RegistroDePruebas();
        var servicio = await Abrir(registro);
        servicio.Empezar();
        await Hasta(() => servicio.Guardado.Pendientes == 0);

        registro.Conectada = false;
        var cierre = servicio.CerrarAsync(TimeSpan.FromSeconds(5));
        await Hasta(() => Esperar(cierre.IsCompleted));
        Assert.False(await cierre);
        Assert.Equal(1, servicio.Guardado.Pendientes);

        registro.Conectada = true;
        cierre = servicio.CerrarAsync(TimeSpan.FromSeconds(5));
        await Hasta(() => Esperar(cierre.IsCompleted));
        Assert.True(await cierre);
        Assert.Equal("1 Interrumpido", registro.Guardado[^1]);
    }

    [Fact]
    public async Task Sin_base_de_datos_funciona_igual_y_dice_que_no_se_guarda()
    {
        var servicio = ServicioProduccion.SinGuardar(_reloj);
        _abiertos.Add(servicio);
        servicio.Empezar();
        servicio.Linea.TerminarLote();
        Assert.False(servicio.SeGuarda);
        Assert.Equal(900, servicio.ProductoTerminado.Sum(l => l.Botellas));
        Assert.True(await servicio.CerrarAsync(TimeSpan.FromSeconds(5)));
    }

    private async Task<ServicioProduccion> Abrir(RegistroDePruebas registro)
    {
        var servicio = await ServicioProduccion.AbrirAsync(registro, _reloj, TestContext.Current.CancellationToken);
        _abiertos.Add(servicio);
        return servicio;
    }

    /// <summary>Hace correr el reloj de mentira, para que venzan las esperas entre un intento y otro.</summary>
    private bool Esperar(bool listo)
    {
        if (!listo) _reloj.Advance(TimeSpan.FromMilliseconds(500));
        return listo;
    }

    /// <summary>El guardado va en otro hilo: se le da un momento.</summary>
    private static async Task Hasta(Func<bool> condicion)
    {
        for (var i = 0; i < 1000 && !condicion(); i++) await Task.Delay(5, TestContext.Current.CancellationToken);
        Assert.True(condicion(), "No ha llegado a pasar.");
    }
}
