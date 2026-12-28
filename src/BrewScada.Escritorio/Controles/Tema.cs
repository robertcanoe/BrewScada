namespace BrewScada.Escritorio.Controles;

/// <summary>
/// Los colores y las letras. La pantalla es casi toda gris a propósito, como en una sala de control: el ámbar dice dónde está el lote, y el rojo se
/// guarda para lo que pide que alguien haga algo.
/// </summary>
internal static class Tema
{
    public static readonly Color Fondo = Color.FromArgb(0x13, 0x17, 0x1B);
    public static readonly Color Panel = Color.FromArgb(0x1E, 0x24, 0x2B);
    public static readonly Color Realce = Color.FromArgb(0x2C, 0x35, 0x3F);
    public static readonly Color Hueco = Color.FromArgb(0x10, 0x14, 0x18);
    public static readonly Color Borde = Color.FromArgb(0x33, 0x3D, 0x48);
    public static readonly Color Apagado = Color.FromArgb(0x55, 0x61, 0x6E);
    public static readonly Color Nivel = Color.FromArgb(0x8F, 0xA1, 0xB3);
    public static readonly Color TextoSuave = Color.FromArgb(0x9F, 0xAC, 0xB9);
    public static readonly Color Texto = Color.FromArgb(0xEE, 0xF2, 0xF6);
    public static readonly Color Ambar = Color.FromArgb(0xFF, 0xB5, 0x47);
    public static readonly Color Verde = Color.FromArgb(0x7C, 0xD9, 0x9B);
    public static readonly Color Rojo = Color.FromArgb(0xFF, 0x86, 0x78);

    public static readonly Font Normal = new("Segoe UI", 9.75f);
    public static readonly Font Destacada = new("Segoe UI Semibold", 9.75f);
    public static readonly Font Pequena = new("Segoe UI", 8.5f);
    public static readonly Font Titulo = new("Segoe UI Semibold", 11.25f);

    private const TextFormatFlags EnUnaLinea = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter;

    /// <summary>Una línea de texto. Si no cabe, acaba en puntos suspensivos.</summary>
    public static void Escribir(Graphics g, string texto, Font letra, Rectangle hueco, Color color, HorizontalAlignment lado = HorizontalAlignment.Left) =>
        TextRenderer.DrawText(g, texto, letra, hueco, color, EnUnaLinea | lado switch
        {
            HorizontalAlignment.Right => TextFormatFlags.Right,
            HorizontalAlignment.Center => TextFormatFlags.HorizontalCenter,
            _ => TextFormatFlags.Left,
        });

    /// <summary>Lo que ocupa entero, sin recortar.</summary>
    public static int Ancho(Graphics g, string texto, Font letra) =>
        TextRenderer.MeasureText(g, texto, letra, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;

    /// <summary>Un rectángulo con las esquinas redondas, y su borde si se pide.</summary>
    public static void Redondo(Graphics g, Rectangle r, int radio, Color relleno, Color? borde = null)
    {
        if (r.Width <= 0 || r.Height <= 0) return;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var esquina = new Size(Math.Min(radio * 2, r.Width), Math.Min(radio * 2, r.Height));
        using (var brocha = new SolidBrush(relleno)) g.FillRoundedRectangle(brocha, r, esquina);
        if (borde is not { } color) return;
        using var lapiz = new Pen(color);
        g.DrawRoundedRectangle(lapiz, r with { Width = r.Width - 1, Height = r.Height - 1 }, esquina);
    }
}
