using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using BrewScada.Aplicacion;
using BrewScada.Infraestructura;
using BrewScada.Infraestructura.Mongo;

namespace BrewScada.Escritorio;

internal static class Programa
{
    private const int Restaurar = 9;

    [STAThread]
    private static void Main()
    {
        // Dos ventanas a la vez se pisarían el almacén en la base de datos.
        using var unica = new Mutex(initiallyOwned: true, @"Local\BrewScada", out var esLaPrimera);
        if (!esLaPrimera)
        {
            TraerAlFrenteLaOtra();
            return;
        }

        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = Textos.Cultura;
        ApplicationConfiguration.Initialize();
        Application.SetColorMode(SystemColorMode.Dark);

        var diario = DiarioErrores.DelUsuario();
        Application.ThreadException += (_, e) => Fallar(diario, e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Fallar(diario, (Exception)e.ExceptionObject);

        using var ventana = new VentanaPrincipal(AbrirRegistro, diario, TimeProvider.System);
        Application.Run(ventana);
    }

    private static RegistroMongo AbrirRegistro() => new(Configuracion.Leer(AppContext.BaseDirectory, Environment.GetEnvironmentVariable(Configuracion.Variable)));

    /// <summary>Un fallo que nadie esperaba. No se sabe cómo ha quedado todo, así que es mejor cerrar que seguir.</summary>
    private static void Fallar(DiarioErrores diario, Exception error)
    {
        diario.Anotar("Fallo inesperado", error);
        MessageBox.Show($"BrewScada tiene que cerrarse por un fallo inesperado.\n\nLos detalles están en {diario.Ruta}", "BrewScada", MessageBoxButtons.OK, MessageBoxIcon.Error);
        Environment.Exit(1);
    }

    private static void TraerAlFrenteLaOtra()
    {
        using var esta = Process.GetCurrentProcess();
        foreach (var otra in Process.GetProcessesByName(esta.ProcessName))
        {
            using (otra)
            {
                if (otra.Id == esta.Id || otra.MainWindowHandle == 0) continue;
                if (IsIconic(otra.MainWindowHandle)) ShowWindow(otra.MainWindowHandle, Restaurar);
                SetForegroundWindow(otra.MainWindowHandle);
            }
        }
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsIconic(nint ventana);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ShowWindow(nint ventana, int orden);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetForegroundWindow(nint ventana);
}
