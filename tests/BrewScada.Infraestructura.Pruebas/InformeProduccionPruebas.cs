using System.Globalization;
using BrewScada.Aplicacion;
using BrewScada.Dominio;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace BrewScada.Infraestructura.Pruebas;

public class InformeProduccionPruebas
{
    private static readonly DateTimeOffset _ahora = new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Lleva_cada_lote_con_su_estado_sus_fechas_y_sus_botellas()
    {
        var paginas = Leer(
        [
            new(1, "Lager", EstadoLote.Terminado, _ahora, _ahora.AddHours(103), 900),
            new(2, "Lager", EstadoLote.Terminado, _ahora.AddHours(103), _ahora.AddHours(206), 900),
            new(3, "Lager", EstadoLote.Interrumpido, _ahora.AddHours(206)),
        ]);
        var texto = Assert.Single(paginas);
        Assert.Contains("Registro de producción", texto, StringComparison.Ordinal);
        Assert.Contains("1.800", texto, StringComparison.Ordinal);
        Assert.Contains($"0001 Lager Terminado {Textos.Fecha(_ahora)} {Textos.Fecha(_ahora.AddHours(103))} 900", texto, StringComparison.Ordinal);
        Assert.Contains($"0003 Lager Interrumpido {Textos.Fecha(_ahora.AddHours(206))} — —", texto, StringComparison.Ordinal);
        Assert.Contains("Página 1 de 1", texto, StringComparison.Ordinal);
    }

    [Fact]
    public void Con_muchos_lotes_repite_la_cabecera_en_cada_pagina()
    {
        var paginas = Leer([.. Enumerable.Range(1, 120).Select(i => new Lote(i, "Lager", EstadoLote.Terminado, _ahora, _ahora.AddHours(103), 900))]);
        Assert.True(paginas.Count > 2);
        Assert.All(paginas, p => Assert.Contains("Lote Cerveza Estado Inicio Fin Botellas", p, StringComparison.Ordinal));
        Assert.Contains("0120", paginas[^1], StringComparison.Ordinal);
    }

    [Fact]
    public void Sin_lotes_lo_dice() => Assert.Contains("Todavía no se ha hecho ningún lote.", Assert.Single(Leer([])), StringComparison.Ordinal);

    [Fact]
    public void Sale_en_español_aunque_Windows_este_en_ingles()
    {
        var anterior = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        try
        {
            Assert.Contains("108.000", string.Concat(Leer([.. Enumerable.Range(1, 120).Select(i => new Lote(i, "Lager", EstadoLote.Terminado, _ahora, _ahora.AddHours(103), 900))])), StringComparison.Ordinal);
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }

    /// <summary>La imagen de la documentación, con lotes inventados. Solo se hace si se dice dónde, en la variable <c>CAPTURAS</c>.</summary>
    [Fact]
    public void Captura_para_la_documentacion()
    {
        var carpeta = Environment.GetEnvironmentVariable("CAPTURAS");
        Assert.SkipWhen(string.IsNullOrEmpty(carpeta), "Solo se hace si CAPTURAS dice en qué carpeta.");
        var lotes = new List<Lote>();
        var hora = _ahora.AddDays(-26);
        for (var numero = 1; numero <= 17; numero++)
        {
            var terminado = numero != 4;
            var fin = hora.AddHours(terminado ? 103 : 21);
            lotes.Add(new(numero, "Lager", terminado ? EstadoLote.Terminado : EstadoLote.Interrumpido, hora, fin, terminado ? 900 : 0));
            hora = fin;
        }

        Directory.CreateDirectory(carpeta!);
        InformeProduccion.Documento(lotes, _ahora).GenerateImages(_ => Path.Combine(carpeta!, "informe.png"), new() { ImageFormat = ImageFormat.Png, RasterDpi = 144 });
    }

    private static List<string> Leer(IReadOnlyList<Lote> lotes)
    {
        using var pdf = PdfDocument.Open(InformeProduccion.Crear(lotes, _ahora));
        return [.. pdf.GetPages().Select(p => string.Join(' ', ContentOrderTextExtractor.GetText(p).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)))];
    }
}
