using System.ComponentModel;
using BrewScada.Aplicacion;
using BrewScada.Dominio;
using BrewScada.Escritorio.Dibujo;

namespace BrewScada.Escritorio.Controles;

/// <summary>Cuánto queda de una materia prima, con una marca donde empieza a ser poco.</summary>
internal sealed class NivelMaterial : Control
{
    private Bitmap? _icono;
    private Existencia? _existencia;
    private decimal _porLote;

    public NivelMaterial()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
    }

    [DefaultValue(Material.Malta)]
    public Material Material
    {
        get;
        set
        {
            field = value;
            AccessibleName = value.Nombre();
            _icono?.Dispose();
            _icono = null;
        }
    }

    public void Mostrar(Existencia existencia, decimal porLote)
    {
        if (existencia == _existencia && porLote == _porLote) return;
        (_existencia, _porLote) = (existencia, porLote);
        AccessibleDescription = $"{Textos.Cantidad(Material, existencia.Cantidad)}. {Aviso}";
        Invalidate();
    }

    private bool FaltaParaOtro => _existencia!.Cantidad < _porLote;

    private string Aviso => FaltaParaOtro ? "No llega para otro lote" : _existencia!.EsBaja ? "Queda poco" : $"{Textos.Cantidad(Material, _porLote)} por lote";

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_existencia is not { } hay) return;

        var g = e.Graphics;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        var alerta = hay.EsBaja || FaltaParaOtro;
        int linea = Tema.Destacada.Height, pequena = Tema.Pequena.Height, barra = LogicalToDeviceUnits(5), hueco = LogicalToDeviceUnits(4);
        var y = Math.Max(0, (Height - linea - pequena - barra - 2 * hueco) / 2);

        var icono = LogicalToDeviceUnits(28);
        _icono ??= Recursos.Imagen(Material);
        g.DrawImage(_icono, new Rectangle(0, (Height - icono) / 2, icono, icono));

        var x = icono + LogicalToDeviceUnits(12);
        var ancho = Width - x;
        Tema.Escribir(g, Material.Nombre(), Tema.Normal, new(x, y, ancho, linea), Tema.Texto);
        Tema.Escribir(g, Textos.Cantidad(Material, hay.Cantidad), Tema.Destacada, new(x, y, ancho, linea), alerta ? Tema.Rojo : Tema.Texto, HorizontalAlignment.Right);

        y += linea + hueco;
        Tema.Redondo(g, new(x, y, ancho, barra), barra / 2, Tema.Hueco);
        Tema.Redondo(g, new(x, y, (int)(ancho * hay.Nivel), barra), barra / 2, alerta ? Tema.Rojo : Tema.Nivel);
        if (hay.Capacidad > 0)
        {
            using var marca = new SolidBrush(Tema.TextoSuave);
            g.FillRectangle(marca, x + (int)(ancho * Math.Clamp((double)(hay.Minimo / hay.Capacidad), 0, 1)), y - LogicalToDeviceUnits(2), LogicalToDeviceUnits(1), barra + LogicalToDeviceUnits(4));
        }

        Tema.Escribir(g, Aviso, Tema.Pequena, new(x, y + barra + hueco, ancho, pequena), alerta ? Tema.Rojo : Tema.TextoSuave);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _icono?.Dispose();
        base.Dispose(disposing);
    }
}
