using System.Diagnostics;

namespace BrewScada.Escritorio;

/// <summary>Lo que se le pregunta a quien usa el programa. Aparte de la ventana, para que las pruebas puedan contestar.</summary>
internal interface IDialogos
{
    /// <returns>La ruta elegida, o nulo si no quiere guardarlo.</returns>
    string? DondeGuardarPdf(string nombre);

    bool Preguntar(string titulo, string texto, string si, string no);

    void Avisar(string titulo, string texto);

    void Abrir(string ruta);
}

internal sealed class DialogosWindows(IWin32Window ventana) : IDialogos
{
    public string? DondeGuardarPdf(string nombre)
    {
        using var dialogo = new SaveFileDialog { Title = "Guardar el registro de producción", Filter = "PDF (*.pdf)|*.pdf", DefaultExt = "pdf", FileName = nombre };
        return dialogo.ShowDialog(ventana) == DialogResult.OK ? dialogo.FileName : null;
    }

    public bool Preguntar(string titulo, string texto, string si, string no)
    {
        var aceptar = new TaskDialogButton(si);
        return TaskDialog.ShowDialog(ventana, new() { Caption = "BrewScada", Heading = titulo, Text = texto, AllowCancel = true, Buttons = { aceptar, new TaskDialogButton(no) } }) == aceptar;
    }

    public void Avisar(string titulo, string texto) =>
        TaskDialog.ShowDialog(ventana, new() { Caption = "BrewScada", Heading = titulo, Text = texto, Icon = TaskDialogIcon.Warning, AllowCancel = true, Buttons = { new TaskDialogButton("Cerrar") } });

    public void Abrir(string ruta) => Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true })?.Dispose();
}
