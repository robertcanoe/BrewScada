namespace BrewScada.Dominio.Pruebas;

public class RecetaPruebas
{
    private static readonly Receta _lager = Receta.Lager;

    [Fact]
    public void Un_lote_dura_103_horas_en_la_planta_y_77_segundos_y_medio_en_pantalla()
    {
        Assert.Equal(TimeSpan.FromHours(103), _lager.Duracion);
        Assert.Equal(TimeSpan.FromSeconds(77.5), _lager.EnPantalla);
    }

    [Fact]
    public void Las_etapas_van_en_su_orden() =>
        Assert.Equal([Etapa.Molienda, Etapa.Coccion, Etapa.Fermentacion, Etapa.Embotellado], _lager.Pasos.Select(p => p.Etapa));

    [Theory]
    [InlineData(Material.Malta, 200)]
    [InlineData(Material.Agua, 1200)]
    [InlineData(Material.Lupulo, 3)]
    [InlineData(Material.Levadura, 0.75)]
    [InlineData(Material.Botellas, 1000)]
    public void Cada_lote_gasta_lo_que_pone_en_la_guia(Material material, double cantidad) => Assert.Equal((decimal)cantidad, _lager.GastoDe(material));

    [Fact]
    public void De_mil_botellas_salen_novecientas_porque_se_pierde_una_de_cada_diez()
    {
        Assert.Equal(900, _lager.Botellas);
        Assert.Equal(180, _lager.Aprovechado(200));
        Assert.Equal(0.675m, _lager.Aprovechado(0.75m));
    }

    [Fact]
    public void Un_material_que_se_usa_en_dos_etapas_se_suma()
    {
        var segundo = TimeSpan.FromSeconds(1);
        var receta = new Receta("Con lúpulo en frío", 0, segundo,
        [
            new(Etapa.Coccion, segundo, segundo, [new(Material.Lupulo, 3)]),
            new(Etapa.Fermentacion, segundo, segundo, [new(Material.Lupulo, 2), new(Material.Levadura, 1)]),
        ]);
        Assert.Equal([new Gasto(Material.Lupulo, 5), new Gasto(Material.Levadura, 1)], receta.Gastos);
    }

    [Fact]
    public void No_admite_una_receta_sin_etapas_ni_una_que_lo_pierda_todo()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Receta("Vacía", 0, TimeSpan.Zero, []));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Receta("Toda merma", 1, TimeSpan.Zero, _lager.Pasos));
    }
}
