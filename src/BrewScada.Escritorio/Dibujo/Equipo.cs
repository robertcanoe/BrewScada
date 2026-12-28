using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using BrewScada.Dominio;

namespace BrewScada.Escritorio.Dibujo;

/// <summary>Un equipo de la planta que se va llenando.</summary>
/// <remarks>
/// Hay dos dibujos iguales salvo en lo que llevan dentro. Se pinta el vacío y, encima, el lleno solo hasta donde llega el nivel. Las medidas son
/// las de los SVG de la carpeta <c>arte</c>, de 400 por 300.
/// </remarks>
internal sealed class Equipo : IDisposable
{
    private const float Ancho = 400;
    private const float Alto = 300;

    private readonly Bitmap _vacio;
    private readonly Bitmap _lleno;
    private readonly float _arriba;
    private readonly float _abajo;
    private readonly (float Centro, float Ancho)[] _huecos;
    private Bitmap? _vacioAMedida;
    private Bitmap? _llenoAMedida;

    /// <param name="nombre">El de sus dibujos.</param>
    /// <param name="arriba">Hasta dónde llega el nivel cuando está lleno.</param>
    /// <param name="abajo">Dónde está el nivel cuando está vacío.</param>
    /// <param name="huecos">Lo que se llena, uno detrás de otro: el centro y el ancho.</param>
    private Equipo(string nombre, float arriba, float abajo, params (float Centro, float Ancho)[] huecos)
    {
        _vacio = Recursos.Imagen($"{nombre}-vacio");
        _lleno = Recursos.Imagen($"{nombre}-lleno");
        _arriba = arriba;
        _abajo = abajo;
        _huecos = huecos;
    }

    public static Equipo De(Etapa etapa) => etapa switch
    {
        Etapa.Molienda => new("molienda", 200, 272, (200, Ancho)),
        Etapa.Coccion => new("coccion", 145, 221, (200, Ancho)),
        Etapa.Fermentacion => new("fermentacion", 78, 235, (200, Ancho)),
        // Las cinco botellas se llenan de una en una.
        Etapa.Embotellado => new("embotellado", 98, 238, (72, 60), (136, 60), (200, 60), (264, 60), (328, 60)),
        _ => throw new ArgumentOutOfRangeException(nameof(etapa), etapa, null),
    };

    /// <summary>Lo pinta centrado en ese espacio, tan grande como quepa.</summary>
    /// <param name="enMarcha">Si no lo está, no se pinta lo que haya por debajo del nivel más bajo, que es el fuego de la olla.</param>
    public void Pintar(Graphics g, Rectangle espacio, double avance, bool enMarcha)
    {
        var escala = Math.Min(espacio.Width / Ancho, espacio.Height / Alto);
        var medida = new Size((int)(Ancho * escala), (int)(Alto * escala));
        if (medida.Width < 1 || medida.Height < 1) return;
        AjustarA(medida);

        var origen = new Point(espacio.X + (espacio.Width - medida.Width) / 2, espacio.Y + (espacio.Height - medida.Height) / 2);
        g.DrawImage(_vacioAMedida!, new Rectangle(origen, medida), new Rectangle(Point.Empty, medida), GraphicsUnit.Pixel);
        for (var i = 0; i < _huecos.Length; i++)
        {
            var lleno = (float)Math.Clamp(avance * _huecos.Length - i, 0, 1);
            if (lleno <= 0) break;
            var nivel = _abajo - lleno * (_abajo - _arriba);
            var (centro, ancho) = _huecos[i];
            var trozo = Rectangle.FromLTRB((int)((centro - ancho / 2) * escala), (int)(nivel * escala), (int)((centro + ancho / 2) * escala), enMarcha ? medida.Height : (int)(_abajo * escala) + 1);
            g.DrawImage(_llenoAMedida!, trozo with { X = origen.X + trozo.X, Y = origen.Y + trozo.Y }, trozo, GraphicsUnit.Pixel);
        }
    }

    public void Dispose()
    {
        _vacio.Dispose();
        _lleno.Dispose();
        _vacioAMedida?.Dispose();
        _llenoAMedida?.Dispose();
    }

    /// <summary>Reducir bien una imagen cuesta: se hace una vez por tamaño, y no veinte por segundo.</summary>
    private void AjustarA(Size medida)
    {
        if (_vacioAMedida?.Size == medida) return;
        _vacioAMedida?.Dispose();
        _llenoAMedida?.Dispose();
        _vacioAMedida = Reducir(_vacio, medida);
        _llenoAMedida = Reducir(_lleno, medida);
    }

    private static Bitmap Reducir(Bitmap original, Size medida)
    {
        var reducida = new Bitmap(medida.Width, medida.Height, PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(reducida);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.DrawImage(original, new Rectangle(Point.Empty, medida));
        return reducida;
    }
}
