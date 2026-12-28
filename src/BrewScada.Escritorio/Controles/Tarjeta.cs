using System.ComponentModel;

namespace BrewScada.Escritorio.Controles;

/// <summary>Un panel con las esquinas redondas y un título.</summary>
internal class Tarjeta : Panel
{
    protected const int Radio = 10;

    public Tarjeta()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Tema.Panel;
        ForeColor = Tema.Texto;
    }

    /// <summary>Va arriba a la izquierda. El contenido se separa de él con el <see cref="Control.Padding"/>.</summary>
    [DefaultValue("")]
    public string Titulo { get; set { field = value; AccessibleName = value; Invalidate(); } } = "";

    protected virtual Color Contorno => Tema.Borde;

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? BackColor);
        Tema.Redondo(e.Graphics, ClientRectangle, LogicalToDeviceUnits(Radio), BackColor, Contorno);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Titulo.Length == 0) return;
        var margen = LogicalToDeviceUnits(14);
        Tema.Escribir(e.Graphics, Titulo, Tema.Titulo, new(margen, LogicalToDeviceUnits(10), Width - 2 * margen, LogicalToDeviceUnits(24)), Tema.Texto);
    }
}
