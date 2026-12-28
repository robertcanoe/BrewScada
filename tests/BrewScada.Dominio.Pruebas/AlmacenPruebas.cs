namespace BrewScada.Dominio.Pruebas;

public class AlmacenPruebas
{
    [Fact]
    public void Lleno_llega_para_diez_lotes_justos()
    {
        var almacen = Almacen.Lleno;
        for (var i = 0; i < 10; i++) almacen = almacen.Gastar(Receta.Lager.Gastos);
        Assert.Equal(10, Almacen.Lleno.LotesPosibles(Receta.Lager));
        Assert.All(almacen.Existencias, e => Assert.Equal(0, e.Cantidad));
    }

    [Fact]
    public void Manda_el_material_que_antes_se_acaba()
    {
        var almacen = Almacen.Lleno.Gastar([new(Material.Levadura, 6)]);
        Assert.Equal(2, almacen.LotesPosibles(Receta.Lager));
        Assert.Equal(0, Almacen.Lleno.Gastar([new(Material.Malta, 1801)]).LotesPosibles(Receta.Lager));
    }

    [Fact]
    public void Avisa_por_debajo_del_minimo_y_no_antes()
    {
        Assert.False(Almacen.Lleno.Gastar([new(Material.Malta, 1800)])[Material.Malta].EsBaja);
        Assert.True(Almacen.Lleno.Gastar([new(Material.Malta, 1800.001m)])[Material.Malta].EsBaja);
    }

    [Fact]
    public void Gastar_no_cambia_el_almacen_del_que_se_parte()
    {
        _ = Almacen.Lleno.Gastar(Receta.Lager.Gastos);
        Assert.True(Almacen.Lleno.EstaLleno);
    }

    [Fact]
    public void Reponer_lo_llena_sin_tirar_lo_que_sobra()
    {
        var almacen = new Almacen(Almacen.Lleno.Existencias.Select(e => e.Material == Material.Malta ? e with { Cantidad = 2500 } : e with { Cantidad = 1 })).Reponer();
        Assert.True(almacen.EstaLleno);
        Assert.Equal(2500, almacen[Material.Malta].Cantidad);
        Assert.Equal(1, almacen[Material.Malta].Nivel);
        Assert.Equal(12000, almacen[Material.Agua].Cantidad);
    }

    [Fact]
    public void No_se_puede_gastar_mas_de_lo_que_hay_ni_dejarse_un_material()
    {
        Assert.Throws<ArgumentException>(() => Almacen.Lleno.Gastar([new(Material.Lupulo, 31)]));
        Assert.Throws<ArgumentException>(() => new Almacen(Almacen.Lleno.Existencias.Skip(1)));
    }
}
