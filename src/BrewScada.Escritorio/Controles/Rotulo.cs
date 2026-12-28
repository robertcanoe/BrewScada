using System.ComponentModel;

namespace BrewScada.Escritorio.Controles;

/// <summary>Una línea de texto que puede llevar un piloto delante. A diferencia de la de Windows, no deja un margen propio y queda alineada con lo de al lado.</summary>
internal sealed class Rotulo : Label
{
    public Rotulo() => SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

    /// <summary>El color del piloto. Vacío si no lleva.</summary>
    [DefaultValue(typeof(Color), "")]
    public Color Piloto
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
        var hueco = ClientRectangle;
        if (!Piloto.IsEmpty)
        {
            var lado = LogicalToDeviceUnits(8);
            using var brocha = new SolidBrush(Piloto);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.FillEllipse(brocha, 0, (Height - lado) / 2 + LogicalToDeviceUnits(1), lado, lado);
            hueco = Rectangle.FromLTRB(lado + LogicalToDeviceUnits(8), 0, Width, Height);
        }

        Tema.Escribir(e.Graphics, Text, Font, hueco, ForeColor, TextAlign switch
        {
            ContentAlignment.MiddleRight => HorizontalAlignment.Right,
            ContentAlignment.MiddleCenter => HorizontalAlignment.Center,
            _ => HorizontalAlignment.Left,
        });
    }
}
