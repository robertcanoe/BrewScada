using System.ComponentModel;
using BrewScada.Aplicacion;
using BrewScada.Dominio;
using BrewScada.Escritorio.Controles;
using BrewScada.Infraestructura;
using Microsoft.Extensions.Time.Testing;

namespace BrewScada.Escritorio.Pruebas;

/// <summary>La ventana de verdad, con un reloj y una base de datos de mentira. Las pruebas la usan como una persona: pulsan y leen.</summary>
internal sealed class Escenario : IDisposable
{
    private static readonly TimeSpan _paso = TimeSpan.FromMilliseconds(500);
    private readonly DirectoryInfo _carpeta = Directory.CreateTempSubdirectory("brewscada-");

    private Escenario(RegistroDePruebas registro)
    {
        Registro = registro;
        Ventana = new(() => registro, new DiarioErrores(Path.Combine(_carpeta.FullName, "errores.log"), Reloj), Reloj, Dialogos);
    }

    public FakeTimeProvider Reloj { get; } = new(new DateTimeOffset(2026, 12, 28, 11, 40, 10, TimeSpan.Zero));

    public RegistroDePruebas Registro { get; }

    public DialogosDePruebas Dialogos { get; } = new();

    public VentanaPrincipal Ventana { get; }

    public LineaProduccion Linea => Ventana.Servicio.Linea;

    public string Carpeta => _carpeta.FullName;

    /// <summary>Abre la ventana en su propio hilo, como hace el programa, y le pasa el mando a la prueba.</summary>
    public static Task Probar(Func<Escenario, Task> prueba, RegistroDePruebas? registro = null)
    {
        var fin = new TaskCompletionSource();
        var hilo = new Thread(() =>
        {
            Application.EnableVisualStyles();
            Application.SetColorMode(SystemColorMode.Dark);
            SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            SynchronizationContext.Current!.Post(_ => Correr(), null);
            Application.Run();

            async void Correr()
            {
                try
                {
                    using var escenario = new Escenario(registro ?? new());
                    escenario.Ventana.Show();
                    await escenario.Hasta(() => escenario.Texto("conexion") != "Conectando con MongoDB…");
                    await prueba(escenario);
                    fin.SetResult();
                }
                catch (Exception e)
                {
                    fin.SetException(e);
                }
                finally
                {
                    Application.ExitThread();
                }
            }
        });
        hilo.IsBackground = true;
        hilo.SetApartmentState(ApartmentState.STA);
        hilo.Start();
        return fin.Task.WaitAsync(TimeSpan.FromSeconds(60), TestContext.Current.CancellationToken);
    }

    public T Buscar<T>(string nombre) where T : Control => Ventana.Controls.Find(nombre, searchAllChildren: true).OfType<T>().Single();

    public string Texto(string nombre) => Buscar<Control>(nombre).Text;

    public bool SePuede(string boton) => Buscar<Boton>(boton) is { Enabled: true, Visible: true };

    public void Pulsar(string boton)
    {
        Assert.True(SePuede(boton), $"{boton} no se puede pulsar.");
        Buscar<Boton>(boton).PerformClick();
        Application.DoEvents();
    }

    /// <summary>Le da al contenido de la ventana un tamaño, aunque no quepa en la pantalla donde se ejecutan las pruebas.</summary>
    public TableLayoutPanel Medir(int ancho, int alto)
    {
        var marco = Buscar<TableLayoutPanel>("marco");
        marco.Dock = DockStyle.None;
        marco.Size = new Size(ancho, alto);
        Application.DoEvents();
        return marco;
    }

    /// <summary>Deja pasar tiempo en la planta.</summary>
    public void Pasar(double segundos)
    {
        for (var queda = TimeSpan.FromSeconds(segundos); queda > TimeSpan.Zero; queda -= _paso)
        {
            Reloj.Advance(queda < _paso ? queda : _paso);
            Ventana.PasarElTiempo();
        }

        Application.DoEvents();
    }

    /// <summary>Espera a algo que pasa en segundo plano, como guardar.</summary>
    public async Task Hasta(Func<bool> condicion)
    {
        for (var i = 0; i < 500 && !condicion(); i++)
        {
            await Task.Delay(10, TestContext.Current.CancellationToken);
            Ventana.PasarElTiempo();
        }

        Assert.True(condicion(), "No ha llegado a pasar.");
    }

    public void Dispose()
    {
        // Antes que la carpeta: si sigue intentando guardar, volvería a crear en ella el diario de errores
        Ventana.Servicio.Dispose();
        Ventana.Dispose();
        _carpeta.Delete(recursive: true);
    }
}

/// <summary>Contesta a las preguntas del programa lo que diga la prueba, y las apunta.</summary>
internal sealed class DialogosDePruebas : IDialogos
{
    public Queue<bool> Respuestas { get; } = new();

    public List<string> Vistos { get; } = [];

    public string? Ruta { get; set; }

    public string? Abierto { get; private set; }

    /// <summary>No hay ningún programa para abrir los PDF.</summary>
    public bool SinLector { get; set; }

    public string? DondeGuardarPdf(string nombre)
    {
        Vistos.Add(nombre);
        return Ruta;
    }

    public bool Preguntar(string titulo, string texto, string si, string no)
    {
        Vistos.Add(titulo);
        return Respuestas.TryDequeue(out var respuesta) ? respuesta : throw new InvalidOperationException($"Nadie esperaba esta pregunta: {titulo}");
    }

    public void Avisar(string titulo, string texto) => Vistos.Add(titulo);

    public void Abrir(string ruta) => Abierto = SinLector ? throw new Win32Exception(1155) : ruta;
}
