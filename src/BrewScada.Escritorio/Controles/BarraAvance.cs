using System.ComponentModel;

namespace BrewScada.Escritorio.Controles;

/// <summary>Una barra de progreso, entera o partida en tramos iguales.</summary>
internal sealed class BarraAvance : Control
{
    public BarraAvance()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
        AccessibleRole = AccessibleRole.ProgressBar;
    }

    [DefaultValue(1)]
    public int Tramos { get; set { field = Math.Max(1, value); Invalidate(); } } = 1;

    /// <summary>Entre 0 y 1.</summary>
    [DefaultValue(0.0)]
    public double Avance
    {
        get;
        set
        {
            var nuevo = Math.Clamp(value, 0, 1);
            if (nuevo == field) return;
            field = nuevo;
            AccessibleDescription = $"{(int)(nuevo * 100)} %";
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var separacion = Tramos > 1 ? LogicalToDeviceUnits(3) : 0;
        var ancho = (Width - separacion * (Tramos - 1)) / (float)Tramos;
        for (var i = 0; i < Tramos; i++)
        {
            var tramo = Rectangle.FromLTRB((int)(i * (ancho + separacion)), 0, (int)(i * (ancho + separacion) + ancho), Height);
            Tema.Redondo(e.Graphics, tramo, Height / 2, Tema.Hueco);
            // Hasta que no se ve al menos un círculo entero, la esquina redonda queda deforme.
            var lleno = (int)(tramo.Width * Math.Clamp(Avance * Tramos - i, 0, 1));
            if (lleno >= Height) Tema.Redondo(e.Graphics, tramo with { Width = lleno }, Height / 2, Tema.Ambar);
        }
    }
}
