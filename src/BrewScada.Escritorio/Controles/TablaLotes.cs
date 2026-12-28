using BrewScada.Aplicacion;
using BrewScada.Dominio;

namespace BrewScada.Escritorio.Controles;

/// <summary>Los lotes que hay en el almacén de producto terminado.</summary>
internal sealed class TablaLotes : DataGridView
{
    private IReadOnlyList<Lote> _lotes = [];

    public TablaLotes()
    {
        DoubleBuffered = true;
        ReadOnly = true;
        AllowUserToAddRows = AllowUserToDeleteRows = AllowUserToResizeRows = AllowUserToResizeColumns = false;
        AutoGenerateColumns = false;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        MultiSelect = false;
        RowHeadersVisible = false;
        EnableHeadersVisualStyles = false;
        BorderStyle = BorderStyle.None;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        BackgroundColor = Tema.Panel;
        GridColor = Tema.Borde;
        Font = Tema.Normal;
        ColumnHeadersDefaultCellStyle = Estilo(Tema.Panel, Tema.TextoSuave, Tema.Panel);
        DefaultCellStyle = Estilo(Tema.Panel, Tema.Texto, Tema.Realce);
        // Solo pide las filas que se ven: da igual que haya diez lotes o diez mil.
        VirtualMode = true;
        AccessibleName = "Producto terminado";
    }

    public void Mostrar(IReadOnlyList<Lote> lotes)
    {
        if (ReferenceEquals(lotes, _lotes)) return;
        _lotes = lotes;
        if (Columns.Count == 0) PonerColumnas();
        RowCount = lotes.Count;
        if (lotes.Count > 0) FirstDisplayedScrollingRowIndex = 0;
        ClearSelection();
        Invalidate();
    }

    protected override void OnCellValueNeeded(DataGridViewCellValueEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _lotes.Count) return;
        var lote = _lotes[e.RowIndex];
        e.Value = e.ColumnIndex switch
        {
            0 => $"{lote.Numero:D4}",
            1 => lote.Producto,
            2 => Textos.Fecha(lote.Inicio),
            3 => lote.Fin is { } fin ? Textos.Fecha(fin) : "",
            _ => Textos.Numero(lote.Botellas),
        };
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        AjustarAltura();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AjustarAltura();
    }

    private void AjustarAltura()
    {
        RowTemplate.Height = Font.Height + LogicalToDeviceUnits(9);
        ColumnHeadersHeight = Font.Height + LogicalToDeviceUnits(9);
    }

    /// <summary>No se hace al crear la tabla, porque el diseñador las escribiría otra vez en su archivo.</summary>
    private void PonerColumnas()
    {
        Columna("Lote", 16);
        Columna("Cerveza", 18);
        Columna("Inicio", 26);
        Columna("Fin", 26);
        Columna("Botellas", 14, DataGridViewContentAlignment.MiddleRight);
    }

    private void Columna(string titulo, float peso, DataGridViewContentAlignment alineacion = DataGridViewContentAlignment.MiddleLeft)
    {
        var columna = new DataGridViewTextBoxColumn { HeaderText = titulo, FillWeight = peso, SortMode = DataGridViewColumnSortMode.NotSortable };
        columna.DefaultCellStyle.Alignment = columna.HeaderCell.Style.Alignment = alineacion;
        Columns.Add(columna);
    }

    private static DataGridViewCellStyle Estilo(Color fondo, Color texto, Color elegida) =>
        new() { BackColor = fondo, ForeColor = texto, SelectionBackColor = elegida, SelectionForeColor = texto, Padding = new(2, 0, 2, 0) };
}
