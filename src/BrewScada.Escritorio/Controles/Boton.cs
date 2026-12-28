using System.ComponentModel;

namespace BrewScada.Escritorio.Controles;

/// <summary>Un botón que se lee bien sobre fondo oscuro, también desactivado.</summary>
internal sealed class Boton : Button
{
    private bool _encima;
    private bool _pulsado;

    public Boton()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = Tema.Destacada;
        Cursor = Cursors.Hand;
    }

    /// <summary>El que se espera que se pulse: va en ámbar.</summary>
    [DefaultValue(false)]
    public bool Principal { get; set { field = value; Invalidate(); } }

    protected override void OnMouseEnter(EventArgs e)
    {
        _encima = true;
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _encima = false;
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        _pulsado = true;
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pulsado = false;
        base.OnMouseUp(mevent);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        // Desactivado no se entera de que el ratón se va, y al activarse otra vez parecería que sigue encima.
        if (!Enabled) _encima = _pulsado = false;
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        var g = pevent.Graphics;
        g.Clear(Parent?.BackColor ?? BackColor);
        var (fondo, letra) = (Enabled, Principal) switch
        {
            (false, _) => (Tema.Panel, Tema.Apagado),
            (true, true) => (Tema.Ambar, Tema.Fondo),
            _ => (Tema.Realce, Tema.Texto),
        };
        if (Enabled && _pulsado) fondo = ControlPaint.Dark(fondo, 0.02f);
        else if (Enabled && _encima) fondo = ControlPaint.Light(fondo, 0.25f);

        var radio = LogicalToDeviceUnits(7);
        Tema.Redondo(g, ClientRectangle, radio, fondo, Enabled ? null : Tema.Borde);
        if (Focused && ShowFocusCues)
        {
            var dentro = LogicalToDeviceUnits(3);
            using var lapiz = new Pen(letra, LogicalToDeviceUnits(1));
            g.DrawRoundedRectangle(lapiz, Rectangle.Inflate(ClientRectangle, -dentro, -dentro), new Size(radio, radio));
        }

        var formato = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | (ShowKeyboardCues ? 0 : TextFormatFlags.HidePrefix);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, letra, formato);
    }
}
