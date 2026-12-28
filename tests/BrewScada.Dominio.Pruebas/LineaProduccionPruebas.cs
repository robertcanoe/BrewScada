namespace BrewScada.Dominio.Pruebas;

public class LineaProduccionPruebas
{
    private static readonly DateTimeOffset _ahora = new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
    private static readonly Receta _lager = Receta.Lager;
    private readonly LineaProduccion _linea = new(_lager, Almacen.Lleno);
    private readonly List<Lote> _cambios = [];

    public LineaProduccionPruebas() => _linea.LoteCambiado += _cambios.Add;

    [Fact]
    public void Un_lote_pasa_por_todas_las_etapas_con_sus_horas()
    {
        _linea.Empezar(_ahora);
        Assert.Equal([EstadoEtapa.EnMarcha, EstadoEtapa.EnEspera, EstadoEtapa.EnEspera, EstadoEtapa.EnEspera], Estados());

        Segundos(7.5);
        Assert.Equal([EstadoEtapa.Terminada, EstadoEtapa.EnMarcha, EstadoEtapa.EnEspera, EstadoEtapa.EnEspera], Estados());

        Segundos(15 + 7.5);
        var fermentacion = _linea.Etapas[2];
        Assert.Equal((EstadoEtapa.EnMarcha, 0.5, _ahora.AddHours(3), null), (fermentacion.Estado, fermentacion.Avance, fermentacion.Inicio, fermentacion.Fin));
        Assert.Equal(_ahora.AddHours(3 + 48), _linea.Reloj);

        Segundos(7.5 + 30);
        Assert.All(_linea.Etapas, e => Assert.Equal(EstadoEtapa.Terminada, e.Estado));
        Assert.Equal((_ahora.AddHours(99), _ahora.AddHours(103)), (_linea.Etapas[3].Inicio, _linea.Etapas[3].Fin));
        Assert.True(_linea.EnTraslado);
        Assert.Equal(EstadoLote.EnMarcha, _linea.Lote!.Estado);
    }

    [Fact]
    public void Las_botellas_llegan_al_almacen_al_acabar_el_traslado()
    {
        _linea.Empezar(_ahora);
        Segundos(77.4);
        Assert.Single(_cambios);
        Segundos(0.1);
        Assert.Equal(new Lote(1, "Lager", EstadoLote.Terminado, _ahora, _ahora.AddHours(103), 900), _cambios[1]);
    }

    [Fact]
    public void Cada_etapa_gasta_lo_suyo_al_empezar_y_una_sola_vez()
    {
        _linea.Empezar(_ahora);
        Assert.Equal([1800, 12000, 30, 7.5m, 10000], Cantidades());
        Segundos(7.4);
        Assert.Equal([1800, 12000, 30, 7.5m, 10000], Cantidades());
        Segundos(0.1);
        Assert.Equal([1800, 10800, 27, 7.5m, 10000], Cantidades());
        Segundos(15);
        Assert.Equal([1800, 10800, 27, 6.75m, 10000], Cantidades());
        Segundos(15);
        Assert.Equal([1800, 10800, 27, 6.75m, 9000], Cantidades());
        Segundos(39.9);
        Assert.Equal([1800, 10800, 27, 6.75m, 9000], Cantidades());
    }

    [Fact]
    public void Una_serie_son_diez_lotes_seguidos_que_gastan_todo_el_almacen()
    {
        _linea.Empezar(_ahora);
        Segundos(77.5 * 10);
        var terminados = _cambios.Where(l => l.Estado == EstadoLote.Terminado).ToList();
        Assert.Equal((EstadoLinea.Parada, MotivoParada.SerieCompleta, 10), (_linea.Estado, _linea.Motivo, _linea.LotesHechos));
        Assert.Equal(Enumerable.Range(1, 10), terminados.Select(l => l.Numero));
        Assert.Equal(9000, terminados.Sum(l => l.Botellas));
        Assert.Equal([0, 0, 0, 0, 0], Cantidades());
        Assert.False(_linea.PuedeEmpezar);
    }

    [Fact]
    public void Cada_lote_empieza_cuando_acaba_el_anterior()
    {
        _linea.Empezar(_ahora);
        Segundos(77.5 * 10);
        var terminados = _cambios.Where(l => l.Estado == EstadoLote.Terminado).ToList();
        Assert.All(terminados.Zip(terminados.Skip(1)), par => Assert.Equal(par.First.Fin, par.Second.Inicio));
    }

    [Fact]
    public void Da_igual_avanzar_a_pasitos_que_de_golpe()
    {
        var otra = new LineaProduccion(_lager, Almacen.Lleno);
        _linea.Empezar(_ahora);
        otra.Empezar(_ahora);
        for (var i = 0; i < 6000; i++) _linea.Avanzar(TimeSpan.FromMilliseconds(50));
        otra.Avanzar(TimeSpan.FromMinutes(5));
        Assert.Equal((otra.Lote, otra.Avance, otra.Reloj, otra.LotesHechos), (_linea.Lote, _linea.Avance, _linea.Reloj, _linea.LotesHechos));
        Assert.Equal(otra.Almacen.Existencias, _linea.Almacen.Existencias);
    }

    /// <summary>En la versión 1, parar a mitad de una etapa volvía a gastar lo de esa etapa.</summary>
    [Fact]
    public void Terminar_un_lote_en_cualquier_momento_gasta_lo_mismo_que_dejarlo_acabar()
    {
        for (var segundos = 0.0; segundos < 77.5; segundos += 0.5)
        {
            var linea = new LineaProduccion(_lager, Almacen.Lleno);
            linea.Empezar(_ahora);
            linea.Avanzar(TimeSpan.FromSeconds(segundos));
            linea.TerminarLote();
            Assert.Equal([1800, 10800, 27, 6.75m, 9000], linea.Almacen.Existencias.Select(e => e.Cantidad));
            Assert.Equal(new Lote(1, "Lager", EstadoLote.Terminado, _ahora, _ahora.AddHours(103), 900), linea.Lote);
            Assert.Equal((EstadoLinea.Parada, MotivoParada.Pedida, 1, 1.0), (linea.Estado, linea.Motivo, linea.LotesHechos, linea.Avance));
        }
    }

    [Fact]
    public void Se_puede_terminar_un_lote_que_esta_en_pausa()
    {
        _linea.Empezar(_ahora);
        _linea.Pausar();
        _linea.TerminarLote();
        Assert.Equal((EstadoLinea.Parada, EstadoLote.Terminado), (_linea.Estado, _linea.Lote!.Estado));
    }

    /// <summary>En la versión 1, una pausa al final del lote no impedía que empezara el siguiente.</summary>
    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    [InlineData(67.5)]
    [InlineData(77.4)]
    public void En_pausa_no_pasa_el_tiempo_ni_al_final_del_lote(double segundos)
    {
        _linea.Empezar(_ahora);
        Segundos(segundos);
        var antes = (_linea.Lote, _linea.Avance, _linea.Reloj);
        _linea.Pausar();
        Segundos(3600);
        Assert.Equal(antes, (_linea.Lote, _linea.Avance, _linea.Reloj));
        _linea.Continuar();
        _linea.Avanzar(_lager.EnPantalla - TimeSpan.FromSeconds(segundos));
        Assert.Equal(2, _linea.Lote!.Numero);
    }

    [Fact]
    public void El_avance_va_de_cero_a_uno_sin_saltos()
    {
        Assert.Equal(0, _linea.Avance);
        _linea.Empezar(_ahora);
        var anterior = 0.0;
        for (var i = 0; i < 774; i++)
        {
            Segundos(0.1);
            Assert.InRange(_linea.Avance - anterior, 0, 0.0014);
            anterior = _linea.Avance;
        }

        Assert.InRange(anterior, 0.998, 1);
    }

    [Fact]
    public void Se_para_sola_cuando_no_llega_para_otro_lote()
    {
        var linea = new LineaProduccion(_lager, Almacen.Lleno.Gastar([new(Material.Lupulo, 23)]));
        linea.Empezar(_ahora);
        linea.Avanzar(TimeSpan.FromHours(1));
        Assert.Equal((EstadoLinea.Parada, MotivoParada.FaltaMaterial, 2), (linea.Estado, linea.Motivo, linea.LotesHechos));
        Assert.Equal(1, linea.Almacen[Material.Lupulo].Cantidad);
    }

    [Fact]
    public void Sin_materias_primas_no_empieza_hasta_que_se_reponen()
    {
        var linea = new LineaProduccion(_lager, Almacen.Lleno.Gastar([new(Material.Malta, 1900)]));
        linea.Empezar(_ahora);
        Assert.Null(linea.Lote);
        linea.Reponer();
        linea.Empezar(_ahora);
        Assert.Equal(1, linea.Lote!.Numero);
    }

    [Fact]
    public void Reponer_a_mitad_de_un_lote_no_lo_estropea()
    {
        _linea.Empezar(_ahora);
        Segundos(30);
        _linea.Reponer();
        Assert.True(_linea.Almacen.EstaLleno);
        Segundos(47.5);
        Assert.Equal(9000, _linea.Almacen[Material.Botellas].Cantidad);
        Assert.Equal(1800, _linea.Almacen[Material.Malta].Cantidad);
    }

    [Fact]
    public void Los_numeros_siguen_donde_se_quedaron_y_el_reloj_de_la_planta_no_vuelve_atras()
    {
        var linea = new LineaProduccion(_lager, Almacen.Lleno, ultimoNumero: 41, libreDesde: _ahora.AddDays(30));
        linea.Empezar(_ahora);
        Assert.Equal((42, _ahora.AddDays(30)), (linea.Lote!.Numero, linea.Lote.Inicio));

        linea.TerminarLote();
        linea.Empezar(_ahora.AddDays(90));
        Assert.Equal((43, _ahora.AddDays(90)), (linea.Lote.Numero, linea.Lote.Inicio));
    }

    [Fact]
    public void Un_lote_interrumpido_se_queda_a_medias_y_no_da_botellas()
    {
        _linea.Empezar(_ahora);
        Segundos(15);
        _linea.Interrumpir();
        Assert.Equal(new Lote(1, "Lager", EstadoLote.Interrumpido, _ahora, _ahora.AddHours(2)), _cambios[^1]);
        Assert.Equal(EstadoLinea.Parada, _linea.Estado);
        Assert.InRange(_linea.Avance, 0.1, 0.3);
    }

    [Fact]
    public void Parada_no_hace_caso_a_los_demas_botones()
    {
        _linea.Pausar();
        _linea.Continuar();
        _linea.TerminarLote();
        _linea.Interrumpir();
        Segundos(100);
        Assert.Equal((EstadoLinea.Parada, MotivoParada.Ninguno, 0.0), (_linea.Estado, _linea.Motivo, _linea.Avance));
        Assert.Null(_linea.Reloj);
        Assert.Empty(_cambios);
    }

    [Fact]
    public void Empezar_dos_veces_no_empieza_dos_lotes()
    {
        _linea.Empezar(_ahora);
        _linea.Empezar(_ahora);
        Assert.Single(_cambios);
    }

    [Fact]
    public void El_tiempo_no_puede_ir_hacia_atras() => Assert.Throws<ArgumentOutOfRangeException>(() => _linea.Avanzar(TimeSpan.FromSeconds(-1)));

    private void Segundos(double segundos) => _linea.Avanzar(TimeSpan.FromSeconds(segundos));

    private IEnumerable<EstadoEtapa> Estados() => _linea.Etapas.Select(e => e.Estado);

    private IEnumerable<decimal> Cantidades() => _linea.Almacen.Existencias.Select(e => e.Cantidad);
}
