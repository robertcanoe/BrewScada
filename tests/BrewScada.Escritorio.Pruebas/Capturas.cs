using System.Drawing.Imaging;
using BrewScada.Aplicacion;
using BrewScada.Dominio;

namespace BrewScada.Escritorio.Pruebas;

/// <summary>Las imágenes de la documentación, con lotes inventados. Solo se hacen si se dice dónde, en la variable <c>CAPTURAS</c>.</summary>
public class Capturas
{
    private static readonly DateTimeOffset _hoy = new(2026, 12, 28, 11, 40, 10, TimeSpan.Zero);

    [Fact]
    public Task Recien_abierta() => Hacer("inicio", _ => { }, DatosPlanta.Nueva);

    [Fact]
    public Task En_marcha() => Hacer("en-marcha", e =>
    {
        e.Pulsar("botonEmpezar");
        e.Pasar(77.5 * 2 + 32);
    });

    [Fact]
    public Task En_pausa() => Hacer("en-pausa", e =>
    {
        e.Pulsar("botonEmpezar");
        e.Pasar(77.5 + 57);
        e.Pulsar("botonPausar");
    });

    [Fact]
    public Task Serie_terminada() => Hacer("serie-terminada", e =>
    {
        e.Pulsar("botonReponer");
        e.Pulsar("botonEmpezar");
        e.Pasar(775);
    });

    [Fact]
    public Task Sin_base_de_datos() => Hacer("sin-mongodb", e =>
    {
        e.Pulsar("botonEmpezar");
        e.Pasar(17);
    }, DatosPlanta.Nueva, conectada: false);

    [Fact]
    public Task Conexion_cortada() => Hacer("conexion-cortada", async e =>
    {
        e.Pulsar("botonEmpezar");
        e.Pasar(50);
        await e.Hasta(() => e.Ventana.Servicio.Guardado.Pendientes == 0);
        e.Registro.Conectada = false;
        e.Pasar(40);
        await e.Hasta(() => e.Ventana.Servicio.Guardado.Error is not null);
    });

    private static Task Hacer(string nombre, Action<Escenario> preparar, DatosPlanta? datos = null, bool conectada = true) => Hacer(nombre, e =>
    {
        preparar(e);
        return Task.CompletedTask;
    }, datos, conectada);

    private static Task Hacer(string nombre, Func<Escenario, Task> preparar, DatosPlanta? datos = null, bool conectada = true)
    {
        var carpeta = Environment.GetEnvironmentVariable("CAPTURAS");
        Assert.SkipWhen(string.IsNullOrEmpty(carpeta), "Solo se hacen si CAPTURAS dice en qué carpeta.");
        return Escenario.Probar(async e =>
        {
            await preparar(e);
            var marco = e.Buscar<TableLayoutPanel>("marco");
            using var imagen = new Bitmap(marco.Width, marco.Height);
            using (var g = Graphics.FromImage(imagen)) Pintar(marco, g, Point.Empty);
            Directory.CreateDirectory(carpeta!);
            imagen.Save(Path.Combine(carpeta!, $"{nombre}.png"), ImageFormat.Png);
        }, new(datos ?? ConHistoria()) { Conectada = conectada });
    }

    /// <summary>Windows pinta un control con todo lo que lleva dentro. Wine no, así que se va uno por uno.</summary>
    private static void Pintar(Control control, Graphics g, Point donde)
    {
        using var imagen = new Bitmap(control.Width, control.Height);
        control.DrawToBitmap(imagen, new(Point.Empty, control.Size));
        g.DrawImage(imagen, new Rectangle(donde, control.Size));
        foreach (var hijo in control.Controls.Cast<Control>().Reverse().Where(c => c is { Visible: true, Width: > 0, Height: > 0 })) Pintar(hijo, g, new(donde.X + hijo.Left, donde.Y + hijo.Top));
    }

    /// <summary>Una planta que ya ha hecho unos cuantos lotes, uno de ellos interrumpido.</summary>
    private static DatosPlanta ConHistoria()
    {
        var lotes = new List<Lote>();
        var hora = _hoy.AddDays(-26);
        for (var numero = 1; numero <= 7; numero++)
        {
            var terminado = numero != 4;
            var fin = hora.AddHours(terminado ? 103 : 21);
            lotes.Add(new(numero, "Lager", terminado ? EstadoLote.Terminado : EstadoLote.Interrumpido, hora, fin, terminado ? 900 : 0));
            hora = fin;
        }

        var almacen = Almacen.Lleno;
        for (var i = 0; i < 3; i++) almacen = almacen.Gastar(Receta.Lager.Gastos);
        return new(almacen, lotes, new HashSet<int> { 5, 6, 7 }, 7);
    }
}
