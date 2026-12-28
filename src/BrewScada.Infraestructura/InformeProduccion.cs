using BrewScada.Aplicacion;
using BrewScada.Dominio;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BrewScada.Infraestructura;

/// <summary>El registro de producción en PDF.</summary>
public static class InformeProduccion
{
    private const string Tinta = "#1F2933";
    private const string Suave = "#616E7C";
    private const string Raya = "#E4E7EB";
    private const string Ambar = "#B7650A";

    // Gratuita para particulares y para empresas que facturan menos de un millón de dólares al año.
    static InformeProduccion() => QuestPDF.Settings.License = LicenseType.Community;

    /// <summary>Lo crea en memoria, para que un fallo a mitad no deje un archivo estropeado.</summary>
    public static byte[] Crear(IReadOnlyList<Lote> lotes, DateTimeOffset ahora) => Documento(lotes, ahora).GeneratePdf();

    internal static IDocument Documento(IReadOnlyList<Lote> lotes, DateTimeOffset ahora) => Document.Create(documento => documento.Page(pagina =>
    {
        pagina.Size(PageSizes.A4);
        pagina.Margin(45);
        pagina.DefaultTextStyle(t => t.FontSize(10).FontColor(Tinta));
        pagina.Content().Column(columna =>
        {
            columna.Spacing(18);
            columna.Item().Element(c => Cabecera(c, ahora));
            columna.Item().Element(c => Resumen(c, lotes));
            columna.Item().Element(c => Tabla(c, lotes));
        });
        pagina.Footer().Element(Pie);
    })).WithMetadata(new DocumentMetadata { Title = "Registro de producción", Creator = "BrewScada", Language = "es-ES", CreationDate = ahora, ModifiedDate = ahora });

    private static void Cabecera(IContainer hueco, DateTimeOffset ahora) => hueco.Column(columna =>
    {
        columna.Item().Text("BrewScada").FontSize(10).SemiBold().FontColor(Ambar);
        columna.Item().Text("Registro de producción").FontSize(22).Bold();
        columna.Item().Text($"A {Textos.Fecha(ahora)}").FontColor(Suave);
    });

    private static void Resumen(IContainer hueco, IReadOnlyList<Lote> lotes) => hueco.Row(fila =>
    {
        fila.Spacing(12);
        Cifra(fila, "Lotes terminados", lotes.Count(l => l.Estado == EstadoLote.Terminado));
        Cifra(fila, "Botellas producidas", lotes.Sum(l => l.Botellas));
        Cifra(fila, "Lotes interrumpidos", lotes.Count(l => l.Estado == EstadoLote.Interrumpido));
    });

    private static void Cifra(RowDescriptor fila, string que, int cuanto) => fila.RelativeItem().Border(1).BorderColor(Raya).Padding(12).Column(columna =>
    {
        columna.Item().Text(que).FontSize(9).FontColor(Suave);
        columna.Item().Text(Textos.Numero(cuanto)).FontSize(18).SemiBold();
    });

    private static void Tabla(IContainer hueco, IReadOnlyList<Lote> lotes)
    {
        if (lotes.Count == 0)
        {
            hueco.Text("Todavía no se ha hecho ningún lote.").FontColor(Suave);
            return;
        }

        hueco.Table(tabla =>
        {
            tabla.ColumnsDefinition(columnas =>
            {
                columnas.RelativeColumn(2);
                columnas.RelativeColumn(2);
                columnas.RelativeColumn(2.4f);
                columnas.RelativeColumn(3);
                columnas.RelativeColumn(3);
                columnas.RelativeColumn(2);
            });
            tabla.Header(cabecera =>
            {
                foreach (var titulo in (string[])["Lote", "Cerveza", "Estado", "Inicio", "Fin"]) cabecera.Cell().Element(Titulo).Text(titulo);
                cabecera.Cell().Element(Titulo).AlignRight().Text("Botellas");
            });
            foreach (var lote in lotes)
            {
                tabla.Cell().Element(Celda).Text($"{lote.Numero:D4}").SemiBold();
                tabla.Cell().Element(Celda).Text(lote.Producto);
                tabla.Cell().Element(Celda).Text(Textos.Estado(lote.Estado));
                tabla.Cell().Element(Celda).Text(Textos.Fecha(lote.Inicio));
                tabla.Cell().Element(Celda).Text(lote.Fin is { } fin ? Textos.Fecha(fin) : "—");
                tabla.Cell().Element(Celda).AlignRight().Text(lote.Estado == EstadoLote.Terminado ? Textos.Numero(lote.Botellas) : "—");
            }
        });

        static IContainer Titulo(IContainer celda) => celda.BorderBottom(1).BorderColor(Tinta).PaddingVertical(5).PaddingRight(6).DefaultTextStyle(t => t.SemiBold());

        static IContainer Celda(IContainer celda) => celda.BorderBottom(0.5f).BorderColor(Raya).PaddingVertical(5).PaddingRight(6);
    }

    private static void Pie(IContainer hueco) => hueco.PaddingTop(10).DefaultTextStyle(t => t.FontSize(8).FontColor(Suave)).Row(fila =>
    {
        fila.RelativeItem().Text("Las horas de cada lote son las de la planta, que en la simulación va más deprisa que el reloj.");
        fila.AutoItem().Text(texto =>
        {
            texto.Span("Página ");
            texto.CurrentPageNumber();
            texto.Span(" de ");
            texto.TotalPages();
        });
    });
}
