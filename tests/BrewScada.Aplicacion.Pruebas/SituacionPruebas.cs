using BrewScada.Dominio;

namespace BrewScada.Aplicacion.Pruebas;

public sealed class SituacionPruebas : IDisposable
{
    private readonly ServicioProduccion _servicio = ServicioProduccion.SinGuardar(TimeProvider.System);

    public void Dispose() => _servicio.Dispose();

    [Fact]
    public void Recien_abierta_dice_para_cuantos_lotes_hay() => Assert.Equal(new("Parada", "Lista para empezar", "Hay para 10 lotes"), Ahora());

    [Fact]
    public void En_marcha_y_en_pausa_dice_con_que_lote_esta_y_por_que_etapa_va()
    {
        _servicio.Empezar();
        Assert.Equal(("En marcha", "Lote 0001 · Molienda"), (Ahora().Estado, Ahora().Detalle));
        Segundos(25);
        _servicio.Linea.Pausar();
        Assert.Equal(("En pausa", "Lote 0001 · Fermentación"), (Ahora().Estado, Ahora().Detalle));
        _servicio.Linea.Continuar();
        Segundos(45);
        Assert.Equal(("En marcha", "Lote 0001 · Al almacén"), (Ahora().Estado, Ahora().Detalle));
    }

    [Fact]
    public void Al_terminar_un_lote_antes_de_tiempo_lo_dice()
    {
        _servicio.Empezar();
        _servicio.Linea.TerminarLote();
        Assert.Equal(new("Parada", "Lote 0001 terminado", "Hay para 9 lotes"), Ahora());
    }

    [Fact]
    public void Al_acabar_la_serie_cuenta_lo_que_ha_salido_y_que_no_queda_nada()
    {
        _servicio.Empezar();
        Segundos(775);
        Assert.Equal(new("Serie terminada", "10 lotes y 9.000 botellas", "No llega para otro lote"), Ahora());
    }

    [Fact]
    public async Task Con_el_almacen_a_medias_no_dice_que_esta_lista()
    {
        var datos = DatosPlanta.Nueva with { Almacen = Almacen.Lleno.Gastar([new(Material.Malta, 1900)]) };
        using var servicio = await ServicioProduccion.AbrirAsync(new RegistroDePruebas(datos), TimeProvider.System, TestContext.Current.CancellationToken);
        Assert.Equal(new("Parada", "Faltan materias primas", "No llega para otro lote"), Situacion.De(servicio));
    }

    [Theory]
    [InlineData(200, "200")]
    [InlineData(0.75, "0,75")]
    [InlineData(0.675, "0,675")]
    [InlineData(12000, "12.000")]
    [InlineData(0, "0")]
    public void Los_numeros_se_escriben_a_la_española_y_sin_decimales_que_sobren(double numero, string esperado) => Assert.Equal(esperado, Textos.Numero((decimal)numero));

    private Situacion Ahora() => Situacion.De(_servicio);

    private void Segundos(double segundos) => _servicio.Linea.Avanzar(TimeSpan.FromSeconds(segundos));
}
