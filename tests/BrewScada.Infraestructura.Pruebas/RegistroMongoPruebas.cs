using BrewScada.Aplicacion;
using BrewScada.Dominio;
using BrewScada.Infraestructura.Mongo;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BrewScada.Infraestructura.Pruebas;

public sealed class RegistroMongoPruebas : IDisposable
{
    private static readonly DateTimeOffset _inicio = new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
    private static readonly FilterDefinition<BsonDocument> _todos = FilterDefinition<BsonDocument>.Empty;
    private readonly BaseDePruebas _base = new();

    private static CancellationToken Cancelacion => TestContext.Current.CancellationToken;

    public void Dispose() => _base.Dispose();

    [Fact]
    public async Task Una_base_de_datos_vacia_es_una_planta_nueva()
    {
        var datos = await _base.Registro.CargarAsync(Cancelacion);
        Assert.Equal(Almacen.Lleno.Existencias, datos.Almacen.Existencias);
        Assert.Equal((0, 0, 0), (datos.Lotes.Count, datos.EnAlmacen.Count, datos.UltimoNumero));
    }

    [Fact]
    public async Task Los_lotes_vuelven_como_se_guardaron()
    {
        Lote[] lotes =
        [
            new(1, "Lager", EstadoLote.Terminado, _inicio, _inicio.AddHours(103), 900),
            new(2, "Lager", EstadoLote.Interrumpido, _inicio.AddHours(103), _inicio.AddHours(110)),
            new(3, "Lager", EstadoLote.Interrumpido, _inicio.AddHours(110)),
            new(4, "Lager", EstadoLote.EnMarcha, _inicio.AddHours(200)),
        ];
        foreach (var lote in lotes) await _base.Registro.GuardarLoteAsync(lote, Cancelacion);

        var datos = await _base.Registro.CargarAsync(Cancelacion);
        Assert.Equal(lotes, datos.Lotes);
        Assert.Equal([1], datos.EnAlmacen);
        Assert.Equal(4, datos.UltimoNumero);
    }

    [Fact]
    public async Task Guardar_dos_veces_lo_mismo_lo_deja_igual_que_una()
    {
        var lote = new Lote(1, "Lager", EstadoLote.Terminado, _inicio, _inicio.AddHours(103), 900);
        var almacen = Almacen.Lleno.Gastar(Receta.Lager.Gastos);
        for (var i = 0; i < 2; i++)
        {
            await _base.Registro.GuardarLoteAsync(lote, Cancelacion);
            await _base.Registro.GuardarAlmacenAsync(almacen, Cancelacion);
        }

        var datos = await _base.Registro.CargarAsync(Cancelacion);
        Assert.Equal([lote], datos.Lotes);
        Assert.Equal(almacen.Existencias, datos.Almacen.Existencias);
        foreach (var (coleccion, documentos) in (ValueTuple<string, int>[])[("Produccion", 1), ("BatchesBotellas", 1), ("Counters", 1), ("Ingredientes", 5)])
        {
            Assert.Equal(documentos, await _base[coleccion].CountDocumentsAsync(_todos, cancellationToken: Cancelacion));
        }
    }

    [Fact]
    public async Task Vaciar_el_producto_no_borra_los_lotes()
    {
        await _base.Registro.GuardarLoteAsync(new(1, "Lager", EstadoLote.Terminado, _inicio, _inicio.AddHours(103), 900), Cancelacion);
        await _base.Registro.VaciarProductoAsync(Cancelacion);
        var datos = await _base.Registro.CargarAsync(Cancelacion);
        Assert.Empty(datos.EnAlmacen);
        Assert.Equal(900, Assert.Single(datos.Lotes).Botellas);
    }

    [Fact]
    public async Task El_numero_no_se_reutiliza_aunque_se_borren_los_lotes()
    {
        await _base.Registro.GuardarLoteAsync(new(9, "Lager", EstadoLote.EnMarcha, _inicio), Cancelacion);
        await _base["Produccion"].DeleteManyAsync(_todos, Cancelacion);
        Assert.Equal(9, (await _base.Registro.CargarAsync(Cancelacion)).UltimoNumero);
    }

    [Fact]
    public async Task Lee_lo_que_dejo_la_version_1()
    {
        await _base.PonerDatosDeLaVersion1(Cancelacion);
        var datos = await _base.Registro.CargarAsync(Cancelacion);

        // Guardaba dos veces el primer lote de cada serie, y todos como empezados. El tercero es el que estaba en marcha al cerrarla.
        Assert.Equal([(1, EstadoLote.Terminado, 900), (2, EstadoLote.Terminado, 900), (3, EstadoLote.EnMarcha, 0)], datos.Lotes.Select(l => (l.Numero, l.Estado, l.Botellas)));
        Assert.Equal(new DateTimeOffset(2026, 12, 28, 6, 42, 12, 568, TimeSpan.Zero), datos.Lotes[0].Inicio);
        Assert.Equal(datos.Lotes[0].Inicio.AddHours(103), datos.Lotes[0].Fin);
        Assert.Equal([1, 2], datos.EnAlmacen.Order());
        Assert.Equal(3, datos.UltimoNumero);
        Assert.Equal((2000m, 900m), (datos.Almacen[Material.Malta].Cantidad, datos.Almacen[Material.Botellas].Minimo));
    }

    [Fact]
    public async Task Los_lotes_de_la_version_1_siguen_terminados_despues_de_vaciar_el_almacen()
    {
        await _base.PonerDatosDeLaVersion1(Cancelacion);
        using (var servicio = await ServicioProduccion.AbrirAsync(_base.Registro, TimeProvider.System, Cancelacion))
        {
            servicio.VaciarProducto();
            Assert.True(await servicio.CerrarAsync(TimeSpan.FromSeconds(10)));
        }

        var datos = await _base.Registro.CargarAsync(Cancelacion);
        Assert.Equal([EstadoLote.Terminado, EstadoLote.Terminado, EstadoLote.Interrumpido], datos.Lotes.Select(l => l.Estado));
        Assert.Empty(datos.EnAlmacen);
    }

    /// <summary>Con el controlador anterior a la 3.0, los decimales se guardaban como texto.</summary>
    [Fact]
    public async Task Entiende_las_cantidades_guardadas_como_texto_y_no_admite_negativas()
    {
        await _base["Ingredientes"].InsertManyAsync(
        [
            new() { { "Nombre", "Levadura" }, { "Cantidad", "5.25" }, { "UmbralMinimo", "0.75" } },
            new() { { "Nombre", "malta" }, { "Cantidad", -200 }, { "UmbralMinimo", 200 }, { "Proveedor", "Un campo que no conoce" } },
        ], cancellationToken: Cancelacion);
        var almacen = (await _base.Registro.CargarAsync(Cancelacion)).Almacen;
        Assert.Equal((5.25m, 0m, 12000m), (almacen[Material.Levadura].Cantidad, almacen[Material.Malta].Cantidad, almacen[Material.Agua].Cantidad));
    }

    [Fact]
    public async Task No_se_atraganta_con_un_lote_que_no_es_suyo()
    {
        await _base["Produccion"].InsertOneAsync(new() { { "BatchName", "Batch_Unknown" }, { "Status", "Started" }, { "StartDate", _inicio.UtcDateTime } }, cancellationToken: Cancelacion);
        Assert.Empty((await _base.Registro.CargarAsync(Cancelacion)).Lotes);
    }

    [Fact]
    public async Task Una_serie_entera_se_recupera_al_volver_a_abrir()
    {
        using (var servicio = await ServicioProduccion.AbrirAsync(_base.Registro, TimeProvider.System, Cancelacion))
        {
            servicio.Empezar();
            servicio.Linea.Avanzar(TimeSpan.FromSeconds(77.5 * 3 + 40));
            Assert.True(await servicio.CerrarAsync(TimeSpan.FromSeconds(10)));
        }

        using var otra = new RegistroMongo(_base.Configuracion);
        using var despues = await ServicioProduccion.AbrirAsync(otra, TimeProvider.System, Cancelacion);
        Assert.Equal([EstadoLote.Terminado, EstadoLote.Terminado, EstadoLote.Terminado, EstadoLote.Interrumpido], despues.Lotes.Select(l => l.Estado));
        Assert.Equal([3, 2, 1], despues.ProductoTerminado.Select(l => l.Numero));
        Assert.Equal([1200, 7200, 18, 4.5m, 6000], despues.Linea.Almacen.Existencias.Select(e => e.Cantidad));
        despues.Empezar();
        Assert.Equal(5, despues.Linea.Lote!.Numero);
        Assert.Equal(despues.Lotes[3].Fin, despues.Linea.Lote.Inicio);
    }
}
