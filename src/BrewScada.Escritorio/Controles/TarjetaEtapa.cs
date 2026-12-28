using System.ComponentModel;
using BrewScada.Aplicacion;
using BrewScada.Dominio;
using BrewScada.Escritorio.Dibujo;

namespace BrewScada.Escritorio.Controles;

/// <summary>Una etapa de la planta: su equipo, que se va llenando, y lo que gasta y dura.</summary>
internal sealed class TarjetaEtapa : Tarjeta
{
    private const int Lineas = 4;
    private const string SinFecha = "—";

    private Equipo? _equipo;
    private Contenido? _contenido;

    [DefaultValue(Etapa.Molienda)]
    public Etapa Etapa
    {
        get;
        set
        {
            field = value;
            Titulo = Textos.Etapa(value);
            _equipo?.Dispose();
            _equipo = null;
        }
    }

    protected override Color Contorno => _contenido is { Estado: EstadoEtapa.EnMarcha } ? Tema.Ambar : Tema.Borde;

    public void Mostrar(SituacionEtapa etapa, Receta receta, bool enPausa)
    {
        var nuevo = new Contenido(etapa.Estado, etapa.Avance, enPausa, etapa.Inicio, etapa.Fin);
        if (nuevo == _contenido) return;
        _contenido = nuevo with { Paso = etapa.Paso, Receta = receta };
        AccessibleDescription = $"{TextoEstado(_contenido)}. {string.Join(". ", Filas(_contenido).Select(f => f.Queda is null ? $"{f.Que} {f.Valor}" : $"{f.Que} {f.Valor}, quedan {f.Queda}"))}";
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_contenido is not { } c) return;

        var g = e.Graphics;
        var margen = LogicalToDeviceUnits(14);
        var linea = Math.Max(LogicalToDeviceUnits(17), Tema.Normal.Height);
        var ancho = Width - 2 * margen;

        var color = c.Estado switch { EstadoEtapa.EnMarcha => Tema.Ambar, EstadoEtapa.Terminada => Tema.Verde, _ => Tema.TextoSuave };
        Tema.Escribir(g, TextoEstado(c), Tema.Destacada, new(margen, LogicalToDeviceUnits(10), ancho, LogicalToDeviceUnits(24)), color, HorizontalAlignment.Right);

        // De abajo arriba: los datos, la barra y, en lo que quede, el equipo.
        var y = Height - LogicalToDeviceUnits(10) - Lineas * linea;
        var filas = Filas(c);
        for (var i = 0; i < filas.Count; i++)
        {
            var hueco = new Rectangle(margen, y + (Lineas - filas.Count + i) * linea, ancho, linea);
            Tema.Escribir(g, filas[i].Que, Tema.Normal, hueco, Tema.TextoSuave);
            if (filas[i].Queda is { } queda) hueco.Width = EscribirLoQueQueda(g, queda, hueco);
            Tema.Escribir(g, filas[i].Valor, Tema.Normal, hueco, filas[i].Valor == SinFecha ? Tema.Apagado : Tema.Texto, HorizontalAlignment.Right);
        }

        var barra = new Rectangle(margen, y - LogicalToDeviceUnits(12), ancho, LogicalToDeviceUnits(5));
        Tema.Redondo(g, barra, barra.Height / 2, Tema.Hueco);
        Tema.Redondo(g, barra with { Width = (int)(ancho * c.Avance) }, barra.Height / 2, color);

        var arriba = LogicalToDeviceUnits(40);
        _equipo ??= Equipo.De(Etapa);
        _equipo.Pintar(g, new(margen, arriba, ancho, barra.Y - LogicalToDeviceUnits(8) - arriba), c.Avance, c.Estado == EstadoEtapa.EnMarcha);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _equipo?.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Lo que queda, con una flecha delante. La flecha se dibuja porque no todas las letras la traen.</summary>
    /// <returns>El ancho que deja libre a su izquierda.</returns>
    private int EscribirLoQueQueda(Graphics g, string queda, Rectangle hueco)
    {
        Tema.Escribir(g, queda, Tema.Normal, hueco, Tema.Texto, HorizontalAlignment.Right);
        int separacion = LogicalToDeviceUnits(6), largo = LogicalToDeviceUnits(10), punta = LogicalToDeviceUnits(3);
        var x = hueco.Right - Tema.Ancho(g, queda, Tema.Normal) - separacion;
        var y = hueco.Y + hueco.Height / 2 + LogicalToDeviceUnits(1);
        using var lapiz = new Pen(Tema.TextoSuave, LogicalToDeviceUnits(1));
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.DrawLine(lapiz, x - largo, y, x, y);
        g.DrawLines(lapiz, [new Point(x - punta, y - punta), new Point(x, y), new Point(x - punta, y + punta)]);
        return x - largo - separacion - hueco.X;
    }

    private static string TextoEstado(Contenido c) => c.Estado switch
    {
        EstadoEtapa.EnMarcha => $"{(c.EnPausa ? "En pausa" : "En marcha")} · {(int)(c.Avance * 100)} %",
        EstadoEtapa.Terminada => "Terminada",
        _ => "En espera",
    };

    /// <summary>Lo que gasta, con lo que queda después de la merma, y cuándo empieza y acaba.</summary>
    private static List<(string Que, string Valor, string? Queda)> Filas(Contenido c) =>
    [
        .. c.Paso!.Gastos.Select(g => (g.Material.Nombre(), Textos.Cantidad(g.Material, g.Cantidad), (string?)Textos.Cantidad(g.Material, c.Receta!.Aprovechado(g.Cantidad)))),
        ("Inicio", c.Inicio is { } inicio ? Textos.Fecha(inicio) : SinFecha, null),
        ("Fin", c.Fin is { } fin ? Textos.Fecha(fin) : SinFecha, null),
    ];

    private sealed record Contenido(EstadoEtapa Estado, double Avance, bool EnPausa, DateTimeOffset? Inicio, DateTimeOffset? Fin)
    {
        public PasoReceta? Paso { get; init; }

        public Receta? Receta { get; init; }
    }
}
