using BrewScada.Aplicacion;
using BrewScada.Dominio;
using BrewScada.Escritorio.Controles;

namespace BrewScada.Escritorio.Pruebas;

public class VentanaPruebas
{
    [Fact]
    public Task Al_abrir_se_puede_empezar_con_la_tecla_Intro() => Escenario.Probar(e =>
    {
        Assert.Equal(("Parada", "Lista para empezar", "Hay para 10 lotes"), (e.Texto("estado"), e.Texto("detalle"), e.Texto("materiales")));
        Assert.Equal("Guardando en localhost:27017", e.Texto("conexion"));
        Assert.Matches(@"^BrewScada \d+\.\d+\.\d+$", e.Ventana.Text);
        Assert.Equal("botonEmpezar", e.Ventana.ActiveControl!.Name);
        Assert.Equal((false, false, false, false, false), (e.SePuede("botonPausar"), e.SePuede("botonTerminar"), e.SePuede("botonReponer"), e.SePuede("botonVaciar"), e.SePuede("botonPdf")));
        return Task.CompletedTask;
    });

    [Fact]
    public Task Empezar_pone_en_marcha_un_lote_y_lo_va_ensenando() => Escenario.Probar(e =>
    {
        e.Pulsar("botonEmpezar");
        Assert.Equal(("En marcha", "Lote 0001 · Molienda", "Lote 1 de 10"), (e.Texto("estado"), e.Texto("detalle"), e.Texto("serie")));
        Assert.False(e.SePuede("botonEmpezar"));

        e.Pasar(25);
        Assert.Equal("Lote 0001 · Fermentación", e.Texto("detalle"));
        Assert.StartsWith("En marcha · 16 %. Levadura 0,75 kg, quedan 0,675 kg", e.Buscar<TarjetaEtapa>("etapaFermentacion").AccessibleDescription, StringComparison.Ordinal);
        Assert.True(e.Buscar<Flecha>("flechaFermentacion").Encendida);
        Assert.False(e.Buscar<Flecha>("flechaEmbotellado").Encendida);
        Assert.StartsWith("En la planta: ", e.Texto("relojPlanta"), StringComparison.Ordinal);
        return Task.CompletedTask;
    });

    /// <summary>Si no, al pulsar Empezar el foco acababa en «Vaciar», y otra pulsación de Intro habría vaciado el almacén.</summary>
    [Fact]
    public Task El_foco_no_acaba_en_un_boton_peligroso() => Escenario.Probar(e =>
    {
        e.Pulsar("botonEmpezar");
        Assert.Equal("botonPausar", e.Ventana.ActiveControl!.Name);
        e.Ventana.ActiveControl = e.Buscar<Boton>("botonTerminar");
        e.Pulsar("botonTerminar");
        Assert.Equal("botonEmpezar", e.Ventana.ActiveControl!.Name);
        return Task.CompletedTask;
    });

    [Fact]
    public Task Pausar_para_el_tiempo_y_Continuar_lo_sigue() => Escenario.Probar(e =>
    {
        e.Pulsar("botonEmpezar");
        e.Pasar(70);
        e.Pulsar("botonPausar");
        Assert.Equal(("En pausa", "&Continuar"), (e.Texto("estado"), e.Texto("botonPausar")));
        e.Pasar(60);
        Assert.Equal((1, "Lote 0001 · Al almacén"), (e.Linea.Lote!.Numero, e.Texto("detalle")));
        e.Pulsar("botonPausar");
        e.Pasar(7.5);
        Assert.Equal((2, "&Pausar"), (e.Linea.Lote!.Numero, e.Texto("botonPausar")));
        return Task.CompletedTask;
    });

    [Fact]
    public Task Un_lote_terminado_pasa_a_la_tabla_y_al_total() => Escenario.Probar(e =>
    {
        Assert.True(e.Buscar<Rotulo>("sinProducto").Visible);
        e.Pulsar("botonEmpezar");
        e.Pulsar("botonTerminar");
        var tabla = e.Buscar<TablaLotes>("tablaProducto");
        Assert.Equal((true, 1, "0001", "900"), (tabla.Visible, tabla.RowCount, tabla[0, 0].Value, tabla[4, 0].Value));
        Assert.Equal(["Lote", "Cerveza", "Inicio", "Fin", "Botellas"], tabla.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText));
        Assert.Equal(("900 botellas", "Parada", "Lote 0001 terminado"), (e.Texto("totalProducto"), e.Texto("estado"), e.Texto("detalle")));
        return Task.CompletedTask;
    });

    [Fact]
    public Task Al_acabar_la_serie_hay_que_reponer_para_seguir() => Escenario.Probar(e =>
    {
        e.Pulsar("botonEmpezar");
        e.Pasar(775);
        Assert.Equal(("Serie terminada", "10 lotes y 9.000 botellas", "No llega para otro lote"), (e.Texto("estado"), e.Texto("detalle"), e.Texto("materiales")));
        Assert.Contains("No llega para otro lote", e.Buscar<NivelMaterial>("nivelMalta").AccessibleDescription, StringComparison.Ordinal);
        Assert.False(e.SePuede("botonEmpezar"));
        Assert.True(e.Buscar<Boton>("botonReponer").Principal);

        e.Pulsar("botonReponer");
        Assert.True(e.SePuede("botonEmpezar"));
        Assert.Equal("Hay para 10 lotes", e.Texto("materiales"));
        return Task.CompletedTask;
    });

    [Fact]
    public Task Sin_base_de_datos_lo_dice_y_funciona_igual_hasta_que_se_reintenta() => Escenario.Probar(async e =>
    {
        Assert.Equal("Sin guardar", e.Texto("conexion"));
        Assert.Equal("MongoDB no responde. ¿Está instalado y en marcha? Puedes usar la planta igualmente, pero no se guardará nada.", e.Texto("textoAviso"));
        Assert.True(e.Buscar<Tarjeta>("aviso").Visible);

        e.Pulsar("botonEmpezar");
        Assert.False(e.SePuede("botonReintentar"));
        e.Pulsar("botonTerminar");
        e.Pulsar("botonReintentar");
        await e.Hasta(() => e.SePuede("botonReintentar"));
        Assert.Equal("900 botellas", e.Texto("totalProducto"));

        e.Registro.Conectada = true;
        e.Pulsar("botonReintentar");
        await e.Hasta(() => e.Texto("conexion") == "Guardando en localhost:27017");
        Assert.False(e.Buscar<Tarjeta>("aviso").Visible);
    }, new() { Conectada = false });

    [Fact]
    public Task Si_se_corta_la_conexion_la_planta_sigue_y_lo_pendiente_se_guarda_al_volver() => Escenario.Probar(async e =>
    {
        e.Registro.Conectada = false;
        e.Pulsar("botonEmpezar");
        await e.Hasta(() => e.Texto("conexion") == "Sin conexión · 2 cambios por guardar");
        Assert.Equal("MongoDB no responde. ¿Está instalado y en marcha? La planta sigue, y lo que falta se guardará solo cuando vuelva.", e.Texto("textoAviso"));
        Assert.False(e.SePuede("botonReintentar"));

        e.Registro.Conectada = true;
        await e.Hasta(() =>
        {
            e.Reloj.Advance(TimeSpan.FromMilliseconds(100));
            return e.Texto("conexion") == "Guardando en localhost:27017";
        });
        Assert.False(e.Buscar<Tarjeta>("aviso").Visible);
        Assert.Equal("1 EnMarcha", e.Registro.Guardado[0]);
    });

    [Fact]
    public Task Vaciar_pregunta_antes() => Escenario.Probar(e =>
    {
        e.Pulsar("botonEmpezar");
        e.Pulsar("botonTerminar");
        e.Dialogos.Respuestas.Enqueue(false);
        e.Pulsar("botonVaciar");
        Assert.Equal("900 botellas", e.Texto("totalProducto"));
        e.Dialogos.Respuestas.Enqueue(true);
        e.Pulsar("botonVaciar");
        Assert.Equal(("", 1), (e.Texto("totalProducto"), e.Ventana.Servicio.Lotes.Count));
        Assert.False(e.SePuede("botonVaciar"));
        Assert.True(e.SePuede("botonPdf"));
        return Task.CompletedTask;
    });

    [Fact]
    public Task El_PDF_se_guarda_donde_se_diga_y_se_puede_abrir() => Escenario.Probar(async e =>
    {
        e.Pulsar("botonEmpezar");
        e.Dialogos.Ruta = Path.Combine(e.Carpeta, "registro.pdf");
        e.Dialogos.Respuestas.Enqueue(true);
        e.Pulsar("botonPdf");
        await e.Hasta(() => e.Dialogos.Abierto is not null);
        Assert.Equal(["BrewScada 2026-12-28.pdf", "PDF guardado"], e.Dialogos.Vistos);
        Assert.StartsWith("%PDF", await File.ReadAllTextAsync(e.Dialogos.Abierto!, TestContext.Current.CancellationToken), StringComparison.Ordinal);
    });

    [Fact]
    public Task Si_no_se_puede_guardar_el_PDF_lo_dice() => Escenario.Probar(async e =>
    {
        e.Pulsar("botonEmpezar");
        e.Dialogos.Ruta = Path.Combine(e.Carpeta, "no existe", "registro.pdf");
        e.Pulsar("botonPdf");
        await e.Hasta(() => e.Dialogos.Vistos.Count == 2);
        Assert.Equal("No se ha podido guardar el PDF", e.Dialogos.Vistos[1]);
    });

    [Fact]
    public Task Si_no_hay_con_que_abrir_el_PDF_lo_dice_y_sigue() => Escenario.Probar(async e =>
    {
        e.Pulsar("botonEmpezar");
        e.Dialogos.Ruta = Path.Combine(e.Carpeta, "registro.pdf");
        e.Dialogos.SinLector = true;
        e.Dialogos.Respuestas.Enqueue(true);
        e.Pulsar("botonPdf");
        await e.Hasta(() => e.Dialogos.Vistos.Count == 3);
        Assert.Equal("No se ha podido abrir el PDF", e.Dialogos.Vistos[2]);
        Assert.True(File.Exists(e.Dialogos.Ruta));
    });

    [Fact]
    public Task Con_un_lote_en_marcha_pregunta_antes_de_salir() => Escenario.Probar(async e =>
    {
        var cerrada = false;
        e.Ventana.FormClosed += (_, _) => cerrada = true;
        e.Pulsar("botonEmpezar");
        e.Dialogos.Respuestas.Enqueue(false);
        e.Pulsar("botonSalir");
        Assert.Equal((EstadoLinea.EnMarcha, false), (e.Linea.Estado, cerrada));

        e.Dialogos.Respuestas.Enqueue(true);
        e.Pulsar("botonSalir");
        await e.Hasta(() => cerrada);
        Assert.Equal("1 Interrumpido", e.Registro.Guardado[^1]);
    });

    [Fact]
    public Task Si_al_salir_queda_algo_sin_guardar_deja_esperar_o_irse() => Escenario.Probar(async e =>
    {
        var cerrada = false;
        e.Ventana.FormClosed += (_, _) => cerrada = true;
        e.Registro.Conectada = false;
        e.Pulsar("botonEmpezar");
        foreach (var respuesta in (bool[])[true, true, false]) e.Dialogos.Respuestas.Enqueue(respuesta);
        e.Pulsar("botonSalir");
        await e.Hasta(() =>
        {
            e.Reloj.Advance(TimeSpan.FromSeconds(1));
            return cerrada;
        });
        Assert.Equal(["Hay un lote en marcha", "Quedan cambios sin guardar", "Quedan cambios sin guardar"], e.Dialogos.Vistos);
    });

    [Fact]
    public Task Pulsar_la_X_otra_vez_mientras_guarda_no_se_salta_la_espera() => Escenario.Probar(async e =>
    {
        var cerrada = false;
        e.Ventana.FormClosed += (_, _) => cerrada = true;
        e.Registro.Conectada = false;
        e.Pulsar("botonEmpezar");
        e.Dialogos.Respuestas.Enqueue(true);
        e.Ventana.Close();
        e.Ventana.Close();
        Assert.False(cerrada);

        e.Registro.Conectada = true;
        await e.Hasta(() =>
        {
            e.Reloj.Advance(TimeSpan.FromMilliseconds(100));
            return cerrada;
        });
        Assert.Equal(["Hay un lote en marcha"], e.Dialogos.Vistos);
        Assert.Equal("1 Interrumpido", e.Registro.Guardado[^1]);
    });

    /// <summary>En la versión 1, con la letra de Windows a su tamaño normal, los botones y los paneles recortaban sus textos.</summary>
    [Theory]
    [InlineData(1104, 601)] // La ventana más pequeña que se admite, sin sus bordes
    [InlineData(1264, 681)]
    [InlineData(1904, 1001)]
    public Task Ningun_texto_se_corta_ni_se_sale(int ancho, int alto) => Escenario.Probar(e =>
    {
        var marco = e.Medir(ancho, alto);
        e.Registro.Conectada = false;
        e.Pulsar("botonEmpezar");
        e.Pasar(775);
        foreach (var control in Todos(marco).Where(c => c.Visible))
        {
            Assert.True(control.Parent!.ClientRectangle.Contains(control.Bounds), $"{control.Name} se sale de {control.Parent.Name}: {control.Bounds} en {control.Parent.ClientRectangle}");
            if (control is not (Rotulo or Boton) || control.Name == "textoAviso") continue;
            var texto = TextRenderer.MeasureText(control.Text, control.Font, Size.Empty, TextFormatFlags.NoPadding);
            Assert.True(texto.Width <= control.Width && texto.Height <= control.Height, $"En {control.Name} no cabe «{control.Text}»: necesita {texto} y tiene {control.Size}");
        }

        return Task.CompletedTask;
    });

    [Fact]
    public void El_ancho_de_un_texto_es_el_que_ocupa_entero()
    {
        using var imagen = new Bitmap(400, 50);
        using var g = Graphics.FromImage(imagen);
        Assert.InRange(Tema.Ancho(g, "1.080 L", Tema.Normal), 30, 80);
        Assert.InRange(Tema.Ancho(g, "1.080 L 1.080 L", Tema.Normal), 2 * Tema.Ancho(g, "1.080 L", Tema.Normal), 160);
    }

    private static IEnumerable<Control> Todos(Control raiz) => raiz.Controls.Cast<Control>().Where(c => c is not ScrollBar).SelectMany(c => Todos(c).Prepend(c));
}
