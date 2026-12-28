using System.ComponentModel;
using BrewScada.Aplicacion;
using BrewScada.Dominio;
using BrewScada.Escritorio.Controles;
using BrewScada.Escritorio.Dibujo;
using BrewScada.Infraestructura;
using BrewScada.Infraestructura.Mongo;

namespace BrewScada.Escritorio;

/// <summary>
/// La sala de control. No decide nada: pasa los botones al servicio y, veinte veces por segundo, enseña cómo está la planta.
/// </summary>
internal sealed partial class VentanaPrincipal : Form
{
    private static readonly TimeSpan _esperaAlCerrar = TimeSpan.FromSeconds(5);

    private readonly Func<IRegistroPlanta> _abrirRegistro;
    private readonly TimeProvider _reloj;
    private readonly IDialogos _dialogos;
    private readonly DiarioErrores _diario;
    private readonly TarjetaEtapa[] _etapas;
    private readonly NivelMaterial[] _niveles;
    private IRegistroPlanta? _registro;
    private ServicioProduccion _servicio;

    /// <summary>Por qué no se está guardando nada. Nulo si no ha fallado.</summary>
    private string? _sinRegistro;

    /// <summary>Hasta que no se sabe qué había guardado, no se puede empezar.</summary>
    private bool _conectando = true;

    /// <summary>Se está esperando a que se guarde todo.</summary>
    private bool _cerrando;
    private bool _yaSePuedeCerrar;

    /// <param name="abrirRegistro">Prepara la conexión con la base de datos. Puede fallar, y entonces la planta funciona sin guardar.</param>
    /// <param name="dialogos">Nulo para usar los de Windows.</param>
    public VentanaPrincipal(Func<IRegistroPlanta> abrirRegistro, DiarioErrores diario, TimeProvider reloj, IDialogos? dialogos = null)
    {
        _abrirRegistro = abrirRegistro;
        _diario = diario;
        _reloj = reloj;
        _dialogos = dialogos ?? new DialogosWindows(this);
        _servicio = ServicioProduccion.SinGuardar(reloj);

        InitializeComponent();
        Text = $"BrewScada {typeof(VentanaPrincipal).Assembly.GetName().Version!.ToString(3)}";
        Icon = Recursos.Icono();
        BackColor = Tema.Fondo;
        ForeColor = Tema.Texto;
        conexion.ForeColor = detalle.ForeColor = serie.ForeColor = relojPlanta.ForeColor = totalProducto.ForeColor = sinProducto.ForeColor = Tema.TextoSuave;
        textoAviso.Piloto = Tema.Rojo;
        _etapas = [etapaMolienda, etapaCoccion, etapaFermentacion, etapaEmbotellado];
        _niveles = [nivelMalta, nivelAgua, nivelLupulo, nivelLevadura, nivelBotellas];
        Refrescar();
    }

    internal ServicioProduccion Servicio => _servicio;

    /// <summary>Abre lo que haya guardado. Si no se puede, se sigue con lo que hay en pantalla y se dice que no se guarda.</summary>
    internal async Task ConectarAsync()
    {
        _conectando = true;
        Refrescar();
        try
        {
            // En otro hilo, porque una dirección mongodb+srv:// se busca en internet al preparar la conexión.
            _registro ??= await Task.Run(_abrirRegistro);
            var guardado = await ServicioProduccion.AbrirAsync(_registro, _reloj);
            guardado.Guardado.Fallo += error => _diario.Anotar("Al guardar en MongoDB", error);
            _servicio.Dispose();
            _servicio = guardado;
            _sinRegistro = null;
        }
        catch (Exception error)
        {
            _diario.Anotar("Al conectar con MongoDB", error);
            _sinRegistro = ErroresMongo.Explicar(error);
        }

        _conectando = false;
        if (!IsDisposed) Refrescar();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // En una pantalla pequeña, o con mucha escala, no cabe entera y se quedaría debajo de la barra de tareas.
        var sitio = Screen.FromControl(this).WorkingArea;
        if (Width > sitio.Width || Height > sitio.Height) WindowState = FormWindowState.Maximized;
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        temporizador.Start();
        await ConectarAsync();
        if (!IsDisposed && botonEmpezar.Enabled) ActiveControl = botonEmpezar;
    }

    protected override async void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        // Si es Windows quien se apaga, no hay tiempo de preguntar. El lote en marcha constará como interrumpido al volver a abrir.
        if (_yaSePuedeCerrar || e.CloseReason is CloseReason.WindowsShutDown or CloseReason.TaskManagerClosing) return;

        e.Cancel = true;
        if (_cerrando) return;
        if (_servicio.Linea.Estado != EstadoLinea.Parada
            && !_dialogos.Preguntar("Hay un lote en marcha", "Si sales ahora se queda a medias, y lo que ha gastado no vuelve al almacén.", "Salir", "Seguir")) return;

        _cerrando = true;
        Enabled = false;
        while (!await _servicio.CerrarAsync(_esperaAlCerrar))
        {
            if (!_dialogos.Preguntar("Quedan cambios sin guardar", $"MongoDB no responde y faltan {Textos.Cuenta(_servicio.Guardado.Pendientes, "cambio", "cambios")}. Si sales ahora se pierden.", "Seguir esperando", "Salir")) break;
        }

        _yaSePuedeCerrar = true;
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        temporizador.Stop();
        _servicio.Dispose();
        (_registro as IDisposable)?.Dispose();
        base.OnFormClosed(e);
    }

    /// <summary>Lo que hace el temporizador, veinte veces por segundo.</summary>
    internal void PasarElTiempo() => Hacer(_servicio.Avanzar);

    private void AlPasarElTiempo(object? sender, EventArgs e) => PasarElTiempo();

    private void AlEmpezar(object? sender, EventArgs e) => Hacer(_servicio.Empezar);

    private void AlPausar(object? sender, EventArgs e) => Hacer(_servicio.Linea.Estado == EstadoLinea.EnPausa ? _servicio.Linea.Continuar : _servicio.Linea.Pausar);

    private void AlTerminarLote(object? sender, EventArgs e) => Hacer(_servicio.Linea.TerminarLote);

    private void AlReponer(object? sender, EventArgs e) => Hacer(_servicio.Linea.Reponer);

    private void AlVaciar(object? sender, EventArgs e)
    {
        var botellas = _servicio.ProductoTerminado.Sum(l => l.Botellas);
        if (_dialogos.Preguntar("¿Vaciar el almacén de producto terminado?", $"Salen {Textos.Cuenta(botellas, "botella", "botellas")}. Los lotes siguen en el registro y en el PDF.", "Vaciar", "Cancelar")) Hacer(_servicio.VaciarProducto);
    }

    private async void AlExportarPdf(object? sender, EventArgs e)
    {
        var ahora = _reloj.GetLocalNow();
        if (_dialogos.DondeGuardarPdf($"BrewScada {ahora:yyyy-MM-dd}.pdf") is not { } ruta) return;
        try
        {
            var lotes = _servicio.Lotes.ToList();
            await Task.Run(() => File.WriteAllBytes(ruta, InformeProduccion.Crear(lotes, ahora)));
        }
        catch (Exception error)
        {
            _diario.Anotar("Al crear el PDF", error);
            _dialogos.Avisar("No se ha podido guardar el PDF", error is IOException or UnauthorizedAccessException ? "¿Lo tienes abierto en otro programa? Ciérralo, o guárdalo con otro nombre." : error.Message);
            return;
        }

        if (!_dialogos.Preguntar("PDF guardado", ruta, "Abrir", "Cerrar")) return;
        try
        {
            _dialogos.Abrir(ruta);
        }
        catch (Win32Exception error)
        {
            _diario.Anotar("Al abrir el PDF", error);
            _dialogos.Avisar("No se ha podido abrir el PDF", $"Está guardado, pero Windows no sabe con qué programa abrirlo.\n\n{ruta}");
        }
    }

    private async void AlReintentar(object? sender, EventArgs e) => await ConectarAsync();

    private void AlSalir(object? sender, EventArgs e) => Close();

    private void Hacer(Action accion)
    {
        accion();
        Refrescar();
    }

    private void Refrescar()
    {
        RefrescarPlanta();
        RefrescarBotones();
        RefrescarProducto();
        RefrescarConexion();
        reloj.Text = Textos.FechaConSegundos(_reloj.GetUtcNow());
    }

    private void RefrescarPlanta()
    {
        var (linea, receta) = (_servicio.Linea, _servicio.Receta);
        var enUso = linea.Estado != EstadoLinea.Parada;
        var etapas = linea.Etapas;
        for (var i = 0; i < _etapas.Length; i++) _etapas[i].Mostrar(etapas[i], receta, linea.Estado == EstadoLinea.EnPausa);
        foreach (var nivel in _niveles) nivel.Mostrar(linea.Almacen[nivel.Material], receta.GastoDe(nivel.Material));

        flechaCoccion.Encendida = enUso && etapas[0].Estado == EstadoEtapa.Terminada;
        flechaFermentacion.Encendida = enUso && etapas[1].Estado == EstadoEtapa.Terminada;
        flechaEmbotellado.Encendida = enUso && etapas[2].Estado == EstadoEtapa.Terminada;
        flechaAlmacen.Encendida = linea.EnTraslado;

        var situacion = Situacion.De(_servicio);
        estado.Text = situacion.Estado;
        estado.ForeColor = linea.Estado == EstadoLinea.EnMarcha ? Tema.Ambar : Tema.Texto;
        detalle.Text = situacion.Detalle;
        materiales.Text = situacion.Materiales;
        materiales.ForeColor = linea.Almacen.LotesPosibles(receta) > 0 ? Tema.TextoSuave : Tema.Rojo;
        barraLote.Avance = linea.Avance;
        serie.Text = enUso ? $"Lote {linea.LotesHechos + 1} de {LineaProduccion.LotesPorSerie}" : $"Series de {LineaProduccion.LotesPorSerie} lotes";
        barraSerie.Avance = (linea.LotesHechos + (enUso ? linea.Avance : 0)) / LineaProduccion.LotesPorSerie;
        relojPlanta.Text = linea.Reloj is { } hora ? $"En la planta: {Textos.Fecha(hora)}" : "";
    }

    private void RefrescarBotones()
    {
        var linea = _servicio.Linea;
        var enUso = linea.Estado != EstadoLinea.Parada;
        var enPausa = linea.Estado == EstadoLinea.EnPausa;
        var conElFoco = ActiveControl;
        botonEmpezar.Enabled = linea.PuedeEmpezar && !_conectando;
        botonPausar.Enabled = botonTerminar.Enabled = enUso;
        botonPausar.Text = enPausa ? "&Continuar" : "&Pausar";
        botonPausar.Principal = enPausa;
        botonReponer.Enabled = !linea.Almacen.EstaLleno && !_conectando;
        botonReponer.Principal = !enUso && !linea.PuedeEmpezar;
        botonPdf.Enabled = _servicio.Lotes.Count > 0;
        // Al desactivar un botón, Windows le pasa el foco al siguiente que encuentra, que podía ser «Vaciar».
        if (conElFoco is Boton { Enabled: false }) ActiveControl = ((Boton[])[botonEmpezar, botonPausar, botonReponer]).FirstOrDefault(b => b.Enabled);
    }

    private void RefrescarProducto()
    {
        var terminados = _servicio.ProductoTerminado;
        tablaProducto.Mostrar(terminados);
        tablaProducto.Visible = botonVaciar.Enabled = terminados.Count > 0;
        sinProducto.Visible = terminados.Count == 0;
        totalProducto.Text = terminados.Count == 0 ? "" : $"{Textos.Numero(terminados.Sum(l => l.Botellas))} botellas";
    }

    private void RefrescarConexion()
    {
        var error = _servicio.Guardado.Error;
        (conexion.Text, conexion.Piloto) =
            _conectando ? ("Conectando con MongoDB…", Tema.Apagado)
            : !_servicio.SeGuarda ? ("Sin guardar", Tema.Rojo)
            : error is not null ? ($"Sin conexión · {Textos.Cuenta(_servicio.Guardado.Pendientes, "cambio", "cambios")} por guardar", Tema.Rojo)
            : ($"Guardando en {_registro!.Donde}", Tema.Verde);

        var sinGuardar = !_servicio.SeGuarda && _sinRegistro is not null;
        if (sinGuardar) textoAviso.Text = $"{_sinRegistro} Puedes usar la planta igualmente, pero no se guardará nada.";
        else if (error is not null) textoAviso.Text = $"{ErroresMongo.Explicar(error)} La planta sigue, y lo que falta se guardará solo cuando vuelva.";
        aviso.Visible = sinGuardar || error is not null;
        botonReintentar.Visible = sinGuardar;
        botonReintentar.Enabled = !_conectando && _servicio.Linea.Estado == EstadoLinea.Parada;
    }
}
