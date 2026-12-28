using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace BrewScada.Escritorio.Controles;

internal enum Sentido
{
    Derecha,
    Abajo,
    Izquierda,
}

/// <summary>Por dónde sigue el lote. Se enciende cuando ha pasado por ahí.</summary>
internal sealed class Flecha : Control
{
    public Flecha()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
        AccessibleRole = AccessibleRole.Graphic;
    }

    [DefaultValue(Sentido.Derecha)]
    public Sentido Sentido { get; set { field = value; Invalidate(); } }

    [DefaultValue(false)]
    public bool Encendida
    {
        get;
        set
        {
            if (value == field) return;
            field = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TranslateTransform(Width / 2f, Height / 2f);
        g.RotateTransform(Sentido switch { Sentido.Abajo => 90, Sentido.Izquierda => 180, _ => 0 });

        float largo = LogicalToDeviceUnits(11), punta = LogicalToDeviceUnits(7);
        using var lapiz = new Pen(Encendida ? Tema.Ambar : Tema.Apagado, LogicalToDeviceUnits(3)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawLine(lapiz, -largo, 0, largo, 0);
        g.DrawLines(lapiz, [new PointF(largo - punta, -punta), new PointF(largo, 0), new PointF(largo - punta, punta)]);
    }
}
