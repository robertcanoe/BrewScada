using BrewScada.Dominio;
using BrewScada.Escritorio.Controles;

namespace BrewScada.Escritorio;

partial class VentanaPrincipal
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Código que escribe el diseñador de Windows Forms

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        marco = new TableLayoutPanel();
        cabecera = new TableLayoutPanel();
        conexion = new Rotulo();
        relojPlanta = new Rotulo();
        reloj = new Rotulo();
        botonSalir = new Boton();
        aviso = new Tarjeta();
        contenidoAviso = new TableLayoutPanel();
        textoAviso = new Rotulo();
        botonReintentar = new Boton();
        izquierda = new TableLayoutPanel();
        panelProduccion = new Tarjeta();
        contenidoProduccion = new TableLayoutPanel();
        estado = new Rotulo();
        detalle = new Rotulo();
        barraLote = new BarraAvance();
        serie = new Rotulo();
        barraSerie = new BarraAvance();
        botonEmpezar = new Boton();
        botonPausar = new Boton();
        botonTerminar = new Boton();
        panelMateriales = new Tarjeta();
        contenidoMateriales = new TableLayoutPanel();
        nivelMalta = new NivelMaterial();
        nivelAgua = new NivelMaterial();
        nivelLupulo = new NivelMaterial();
        nivelLevadura = new NivelMaterial();
        nivelBotellas = new NivelMaterial();
        materiales = new Rotulo();
        botonReponer = new Boton();
        proceso = new TableLayoutPanel();
        etapaMolienda = new TarjetaEtapa();
        flechaCoccion = new Flecha();
        etapaCoccion = new TarjetaEtapa();
        flechaFermentacion = new Flecha();
        etapaFermentacion = new TarjetaEtapa();
        flechaEmbotellado = new Flecha();
        etapaEmbotellado = new TarjetaEtapa();
        flechaAlmacen = new Flecha();
        panelProducto = new Tarjeta();
        contenidoProducto = new TableLayoutPanel();
        cabeceraProducto = new TableLayoutPanel();
        tituloProducto = new Rotulo();
        totalProducto = new Rotulo();
        botonVaciar = new Boton();
        botonPdf = new Boton();
        tablaProducto = new TablaLotes();
        sinProducto = new Rotulo();
        temporizador = new System.Windows.Forms.Timer(components);
        marco.SuspendLayout();
        cabecera.SuspendLayout();
        aviso.SuspendLayout();
        contenidoAviso.SuspendLayout();
        izquierda.SuspendLayout();
        panelProduccion.SuspendLayout();
        contenidoProduccion.SuspendLayout();
        panelMateriales.SuspendLayout();
        contenidoMateriales.SuspendLayout();
        proceso.SuspendLayout();
        panelProducto.SuspendLayout();
        contenidoProducto.SuspendLayout();
        cabeceraProducto.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)tablaProducto).BeginInit();
        SuspendLayout();
        //
        // marco
        //
        marco.ColumnCount = 2;
        marco.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        marco.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        marco.Controls.Add(cabecera, 0, 0);
        marco.SetColumnSpan(cabecera, 2);
        marco.Controls.Add(aviso, 0, 1);
        marco.SetColumnSpan(aviso, 2);
        marco.Controls.Add(izquierda, 0, 2);
        marco.Controls.Add(proceso, 1, 2);
        marco.RowCount = 3;
        marco.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        marco.RowStyles.Add(new RowStyle());
        marco.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        marco.Dock = DockStyle.Fill;
        marco.Location = new Point(0, 0);
        marco.Padding = new Padding(16, 6, 16, 16);
        marco.Size = new Size(1264, 681);
        marco.TabIndex = 0;
        marco.Name = "marco";
        //
        // cabecera
        //
        cabecera.ColumnCount = 4;
        cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cabecera.ColumnStyles.Add(new ColumnStyle());
        cabecera.ColumnStyles.Add(new ColumnStyle());
        cabecera.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
        cabecera.Controls.Add(conexion, 0, 0);
        cabecera.Controls.Add(relojPlanta, 1, 0);
        cabecera.Controls.Add(reloj, 2, 0);
        cabecera.Controls.Add(botonSalir, 3, 0);
        cabecera.RowCount = 1;
        cabecera.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cabecera.Dock = DockStyle.Fill;
        cabecera.Margin = new Padding(0, 0, 0, 6);
        cabecera.TabIndex = 3;
        cabecera.Name = "cabecera";
        //
        // conexion
        //
        conexion.Dock = DockStyle.Fill;
        conexion.Margin = new Padding(0);
        conexion.TextAlign = ContentAlignment.MiddleLeft;
        conexion.TabIndex = 0;
        conexion.Name = "conexion";
        //
        // relojPlanta
        //
        relojPlanta.AutoSize = true;
        relojPlanta.Dock = DockStyle.Fill;
        relojPlanta.Margin = new Padding(0, 0, 20, 0);
        relojPlanta.TextAlign = ContentAlignment.MiddleRight;
        relojPlanta.TabIndex = 1;
        relojPlanta.Name = "relojPlanta";
        //
        // reloj
        //
        reloj.AutoSize = true;
        reloj.Dock = DockStyle.Fill;
        reloj.Font = new Font("Segoe UI Semibold", 9.75F);
        reloj.Margin = new Padding(0, 0, 16, 0);
        reloj.TextAlign = ContentAlignment.MiddleRight;
        reloj.TabIndex = 2;
        reloj.Name = "reloj";
        //
        // botonSalir
        //
        botonSalir.Dock = DockStyle.Fill;
        botonSalir.Margin = new Padding(0, 3, 0, 3);
        botonSalir.TabIndex = 3;
        botonSalir.Text = "&Salir";
        botonSalir.Click += AlSalir;
        botonSalir.Name = "botonSalir";
        //
        // aviso
        //
        aviso.Controls.Add(contenidoAviso);
        aviso.Dock = DockStyle.Fill;
        aviso.Margin = new Padding(0, 0, 0, 12);
        aviso.MinimumSize = new Size(0, 46);
        aviso.Padding = new Padding(14, 7, 8, 7);
        aviso.Size = new Size(1232, 46);
        aviso.TabIndex = 0;
        aviso.Visible = false;
        aviso.Name = "aviso";
        //
        // contenidoAviso
        //
        contenidoAviso.ColumnCount = 2;
        contenidoAviso.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenidoAviso.ColumnStyles.Add(new ColumnStyle());
        contenidoAviso.Controls.Add(textoAviso, 0, 0);
        contenidoAviso.Controls.Add(botonReintentar, 1, 0);
        contenidoAviso.RowCount = 1;
        contenidoAviso.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contenidoAviso.Dock = DockStyle.Fill;
        contenidoAviso.Margin = new Padding(0);
        contenidoAviso.TabIndex = 0;
        contenidoAviso.Name = "contenidoAviso";
        //
        // textoAviso
        //
        textoAviso.Dock = DockStyle.Fill;
        textoAviso.Margin = new Padding(0);
        textoAviso.TextAlign = ContentAlignment.MiddleLeft;
        textoAviso.TabIndex = 0;
        textoAviso.Name = "textoAviso";
        //
        // botonReintentar
        //
        botonReintentar.Dock = DockStyle.Fill;
        botonReintentar.Margin = new Padding(0);
        botonReintentar.Size = new Size(104, 32);
        botonReintentar.TabIndex = 1;
        botonReintentar.Text = "&Reintentar";
        botonReintentar.Click += AlReintentar;
        botonReintentar.Name = "botonReintentar";
        //
        // izquierda
        //
        izquierda.ColumnCount = 1;
        izquierda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        izquierda.Controls.Add(panelProduccion, 0, 0);
        izquierda.Controls.Add(panelMateriales, 0, 1);
        izquierda.RowCount = 2;
        izquierda.RowStyles.Add(new RowStyle(SizeType.Absolute, 236F));
        izquierda.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        izquierda.Dock = DockStyle.Fill;
        izquierda.Margin = new Padding(0, 0, 12, 0);
        izquierda.TabIndex = 1;
        izquierda.Name = "izquierda";
        //
        // panelProduccion
        //
        panelProduccion.Controls.Add(contenidoProduccion);
        panelProduccion.Dock = DockStyle.Fill;
        panelProduccion.Margin = new Padding(0, 0, 0, 12);
        panelProduccion.Padding = new Padding(14, 10, 14, 14);
        panelProduccion.TabIndex = 0;
        panelProduccion.Name = "panelProduccion";
        //
        // contenidoProduccion
        //
        contenidoProduccion.ColumnCount = 2;
        contenidoProduccion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        contenidoProduccion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        contenidoProduccion.Controls.Add(estado, 0, 0);
        contenidoProduccion.SetColumnSpan(estado, 2);
        contenidoProduccion.Controls.Add(detalle, 0, 1);
        contenidoProduccion.SetColumnSpan(detalle, 2);
        contenidoProduccion.Controls.Add(barraLote, 0, 2);
        contenidoProduccion.SetColumnSpan(barraLote, 2);
        contenidoProduccion.Controls.Add(serie, 0, 3);
        contenidoProduccion.SetColumnSpan(serie, 2);
        contenidoProduccion.Controls.Add(barraSerie, 0, 4);
        contenidoProduccion.SetColumnSpan(barraSerie, 2);
        contenidoProduccion.Controls.Add(botonEmpezar, 0, 5);
        contenidoProduccion.SetColumnSpan(botonEmpezar, 2);
        contenidoProduccion.Controls.Add(botonPausar, 0, 6);
        contenidoProduccion.Controls.Add(botonTerminar, 1, 6);
        contenidoProduccion.RowCount = 7;
        contenidoProduccion.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        contenidoProduccion.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        contenidoProduccion.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        contenidoProduccion.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        contenidoProduccion.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        contenidoProduccion.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        contenidoProduccion.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        contenidoProduccion.Dock = DockStyle.Fill;
        contenidoProduccion.Margin = new Padding(0);
        contenidoProduccion.TabIndex = 0;
        contenidoProduccion.Name = "contenidoProduccion";
        //
        // estado
        //
        estado.Dock = DockStyle.Fill;
        estado.Font = new Font("Segoe UI Semibold", 15F);
        estado.Margin = new Padding(0);
        estado.TextAlign = ContentAlignment.MiddleLeft;
        estado.TabIndex = 0;
        estado.Name = "estado";
        //
        // detalle
        //
        detalle.Dock = DockStyle.Fill;
        detalle.Margin = new Padding(0);
        detalle.TextAlign = ContentAlignment.MiddleLeft;
        detalle.TabIndex = 1;
        detalle.Name = "detalle";
        //
        // barraLote
        //
        barraLote.AccessibleName = "Avance del lote";
        barraLote.Dock = DockStyle.Fill;
        barraLote.Margin = new Padding(0, 5, 0, 7);
        barraLote.TabIndex = 2;
        barraLote.Name = "barraLote";
        //
        // serie
        //
        serie.Dock = DockStyle.Fill;
        serie.Margin = new Padding(0);
        serie.TextAlign = ContentAlignment.MiddleLeft;
        serie.TabIndex = 3;
        serie.Name = "serie";
        //
        // barraSerie
        //
        barraSerie.AccessibleName = "Avance de la serie";
        barraSerie.Dock = DockStyle.Fill;
        barraSerie.Margin = new Padding(0, 5, 0, 7);
        barraSerie.TabIndex = 4;
        barraSerie.Tramos = 10;
        barraSerie.Name = "barraSerie";
        //
        // botonEmpezar
        //
        botonEmpezar.Dock = DockStyle.Fill;
        botonEmpezar.Margin = new Padding(0, 2, 0, 4);
        botonEmpezar.Principal = true;
        botonEmpezar.TabIndex = 5;
        botonEmpezar.Text = "&Empezar";
        botonEmpezar.Click += AlEmpezar;
        botonEmpezar.Name = "botonEmpezar";
        //
        // botonPausar
        //
        botonPausar.Dock = DockStyle.Fill;
        botonPausar.Margin = new Padding(0, 4, 4, 0);
        botonPausar.TabIndex = 6;
        botonPausar.Text = "&Pausar";
        botonPausar.Click += AlPausar;
        botonPausar.Name = "botonPausar";
        //
        // botonTerminar
        //
        botonTerminar.Dock = DockStyle.Fill;
        botonTerminar.Margin = new Padding(4, 4, 0, 0);
        botonTerminar.TabIndex = 7;
        botonTerminar.Text = "&Terminar lote";
        botonTerminar.Click += AlTerminarLote;
        botonTerminar.Name = "botonTerminar";
        //
        // panelMateriales
        //
        panelMateriales.Controls.Add(contenidoMateriales);
        panelMateriales.Dock = DockStyle.Fill;
        panelMateriales.Margin = new Padding(0);
        panelMateriales.Padding = new Padding(14, 38, 14, 12);
        panelMateriales.TabIndex = 1;
        panelMateriales.Titulo = "Materias primas";
        panelMateriales.Name = "panelMateriales";
        //
        // contenidoMateriales
        //
        contenidoMateriales.ColumnCount = 2;
        contenidoMateriales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenidoMateriales.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        contenidoMateriales.Controls.Add(nivelMalta, 0, 0);
        contenidoMateriales.SetColumnSpan(nivelMalta, 2);
        contenidoMateriales.Controls.Add(nivelAgua, 0, 1);
        contenidoMateriales.SetColumnSpan(nivelAgua, 2);
        contenidoMateriales.Controls.Add(nivelLupulo, 0, 2);
        contenidoMateriales.SetColumnSpan(nivelLupulo, 2);
        contenidoMateriales.Controls.Add(nivelLevadura, 0, 3);
        contenidoMateriales.SetColumnSpan(nivelLevadura, 2);
        contenidoMateriales.Controls.Add(nivelBotellas, 0, 4);
        contenidoMateriales.SetColumnSpan(nivelBotellas, 2);
        contenidoMateriales.Controls.Add(materiales, 0, 5);
        contenidoMateriales.Controls.Add(botonReponer, 1, 5);
        contenidoMateriales.RowCount = 6;
        contenidoMateriales.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        contenidoMateriales.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        contenidoMateriales.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        contenidoMateriales.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        contenidoMateriales.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        contenidoMateriales.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        contenidoMateriales.Dock = DockStyle.Fill;
        contenidoMateriales.Margin = new Padding(0);
        contenidoMateriales.TabIndex = 0;
        contenidoMateriales.Name = "contenidoMateriales";
        //
        // nivelMalta
        //
        nivelMalta.Dock = DockStyle.Fill;
        nivelMalta.Margin = new Padding(0);
        nivelMalta.Material = Material.Malta;
        nivelMalta.TabIndex = 0;
        nivelMalta.Name = "nivelMalta";
        //
        // nivelAgua
        //
        nivelAgua.Dock = DockStyle.Fill;
        nivelAgua.Margin = new Padding(0);
        nivelAgua.Material = Material.Agua;
        nivelAgua.TabIndex = 1;
        nivelAgua.Name = "nivelAgua";
        //
        // nivelLupulo
        //
        nivelLupulo.Dock = DockStyle.Fill;
        nivelLupulo.Margin = new Padding(0);
        nivelLupulo.Material = Material.Lupulo;
        nivelLupulo.TabIndex = 2;
        nivelLupulo.Name = "nivelLupulo";
        //
        // nivelLevadura
        //
        nivelLevadura.Dock = DockStyle.Fill;
        nivelLevadura.Margin = new Padding(0);
        nivelLevadura.Material = Material.Levadura;
        nivelLevadura.TabIndex = 3;
        nivelLevadura.Name = "nivelLevadura";
        //
        // nivelBotellas
        //
        nivelBotellas.Dock = DockStyle.Fill;
        nivelBotellas.Margin = new Padding(0);
        nivelBotellas.Material = Material.Botellas;
        nivelBotellas.TabIndex = 4;
        nivelBotellas.Name = "nivelBotellas";
        //
        // materiales
        //
        materiales.Dock = DockStyle.Fill;
        materiales.Margin = new Padding(0, 6, 6, 0);
        materiales.TextAlign = ContentAlignment.MiddleLeft;
        materiales.TabIndex = 5;
        materiales.Name = "materiales";
        //
        // botonReponer
        //
        botonReponer.Dock = DockStyle.Fill;
        botonReponer.Margin = new Padding(0, 6, 0, 0);
        botonReponer.TabIndex = 6;
        botonReponer.Text = "Rep&oner";
        botonReponer.Click += AlReponer;
        botonReponer.Name = "botonReponer";
        //
        // proceso
        //
        proceso.ColumnCount = 5;
        proceso.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        proceso.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
        proceso.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        proceso.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
        proceso.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        proceso.Controls.Add(etapaMolienda, 0, 0);
        proceso.Controls.Add(flechaCoccion, 1, 0);
        proceso.Controls.Add(etapaCoccion, 2, 0);
        proceso.Controls.Add(flechaFermentacion, 3, 0);
        proceso.Controls.Add(etapaFermentacion, 4, 0);
        proceso.Controls.Add(flechaEmbotellado, 4, 1);
        proceso.Controls.Add(panelProducto, 0, 2);
        proceso.SetColumnSpan(panelProducto, 3);
        proceso.Controls.Add(flechaAlmacen, 3, 2);
        proceso.Controls.Add(etapaEmbotellado, 4, 2);
        proceso.RowCount = 3;
        proceso.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        proceso.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        proceso.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        proceso.Dock = DockStyle.Fill;
        proceso.Margin = new Padding(0);
        proceso.TabIndex = 2;
        proceso.Name = "proceso";
        //
        // etapaMolienda
        //
        etapaMolienda.Etapa = Etapa.Molienda;
        etapaMolienda.Dock = DockStyle.Fill;
        etapaMolienda.Margin = new Padding(0);
        etapaMolienda.TabIndex = 0;
        etapaMolienda.Name = "etapaMolienda";
        //
        // etapaCoccion
        //
        etapaCoccion.Etapa = Etapa.Coccion;
        etapaCoccion.Dock = DockStyle.Fill;
        etapaCoccion.Margin = new Padding(0);
        etapaCoccion.TabIndex = 1;
        etapaCoccion.Name = "etapaCoccion";
        //
        // etapaFermentacion
        //
        etapaFermentacion.Etapa = Etapa.Fermentacion;
        etapaFermentacion.Dock = DockStyle.Fill;
        etapaFermentacion.Margin = new Padding(0);
        etapaFermentacion.TabIndex = 2;
        etapaFermentacion.Name = "etapaFermentacion";
        //
        // etapaEmbotellado
        //
        etapaEmbotellado.Etapa = Etapa.Embotellado;
        etapaEmbotellado.Dock = DockStyle.Fill;
        etapaEmbotellado.Margin = new Padding(0);
        etapaEmbotellado.TabIndex = 3;
        etapaEmbotellado.Name = "etapaEmbotellado";
        //
        // flechaCoccion
        //
        flechaCoccion.Dock = DockStyle.Fill;
        flechaCoccion.Margin = new Padding(0);
        flechaCoccion.TabIndex = 4;
        flechaCoccion.Name = "flechaCoccion";
        //
        // flechaFermentacion
        //
        flechaFermentacion.Dock = DockStyle.Fill;
        flechaFermentacion.Margin = new Padding(0);
        flechaFermentacion.TabIndex = 5;
        flechaFermentacion.Name = "flechaFermentacion";
        //
        // flechaEmbotellado
        //
        flechaEmbotellado.Dock = DockStyle.Fill;
        flechaEmbotellado.Margin = new Padding(0);
        flechaEmbotellado.Sentido = Sentido.Abajo;
        flechaEmbotellado.TabIndex = 6;
        flechaEmbotellado.Name = "flechaEmbotellado";
        //
        // flechaAlmacen
        //
        flechaAlmacen.Dock = DockStyle.Fill;
        flechaAlmacen.Margin = new Padding(0);
        flechaAlmacen.Sentido = Sentido.Izquierda;
        flechaAlmacen.TabIndex = 7;
        flechaAlmacen.Name = "flechaAlmacen";
        //
        // panelProducto
        //
        panelProducto.Controls.Add(contenidoProducto);
        panelProducto.Dock = DockStyle.Fill;
        panelProducto.Margin = new Padding(0);
        panelProducto.Padding = new Padding(14, 8, 14, 12);
        panelProducto.TabIndex = 8;
        panelProducto.Name = "panelProducto";
        //
        // contenidoProducto
        //
        contenidoProducto.ColumnCount = 1;
        contenidoProducto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contenidoProducto.Controls.Add(cabeceraProducto, 0, 0);
        contenidoProducto.Controls.Add(tablaProducto, 0, 1);
        contenidoProducto.Controls.Add(sinProducto, 0, 1);
        contenidoProducto.RowCount = 2;
        contenidoProducto.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        contenidoProducto.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contenidoProducto.Dock = DockStyle.Fill;
        contenidoProducto.Margin = new Padding(0);
        contenidoProducto.TabIndex = 0;
        contenidoProducto.Name = "contenidoProducto";
        //
        // cabeceraProducto
        //
        cabeceraProducto.ColumnCount = 4;
        cabeceraProducto.ColumnStyles.Add(new ColumnStyle());
        cabeceraProducto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cabeceraProducto.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
        cabeceraProducto.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        cabeceraProducto.Controls.Add(tituloProducto, 0, 0);
        cabeceraProducto.Controls.Add(totalProducto, 1, 0);
        cabeceraProducto.Controls.Add(botonVaciar, 2, 0);
        cabeceraProducto.Controls.Add(botonPdf, 3, 0);
        cabeceraProducto.RowCount = 1;
        cabeceraProducto.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cabeceraProducto.Dock = DockStyle.Fill;
        cabeceraProducto.Margin = new Padding(0);
        cabeceraProducto.TabIndex = 0;
        cabeceraProducto.Name = "cabeceraProducto";
        //
        // tituloProducto
        //
        tituloProducto.AutoSize = true;
        tituloProducto.Dock = DockStyle.Fill;
        tituloProducto.Font = new Font("Segoe UI Semibold", 11.25F);
        tituloProducto.Margin = new Padding(0);
        tituloProducto.TextAlign = ContentAlignment.MiddleLeft;
        tituloProducto.TabIndex = 0;
        tituloProducto.Text = "Producto terminado";
        tituloProducto.Name = "tituloProducto";
        //
        // totalProducto
        //
        totalProducto.Dock = DockStyle.Fill;
        totalProducto.Margin = new Padding(10, 2, 0, 0);
        totalProducto.TextAlign = ContentAlignment.MiddleLeft;
        totalProducto.TabIndex = 1;
        totalProducto.Name = "totalProducto";
        //
        // botonVaciar
        //
        botonVaciar.Dock = DockStyle.Fill;
        botonVaciar.Margin = new Padding(0, 3, 4, 5);
        botonVaciar.TabIndex = 2;
        botonVaciar.Text = "&Vaciar";
        botonVaciar.Click += AlVaciar;
        botonVaciar.Name = "botonVaciar";
        //
        // botonPdf
        //
        botonPdf.Dock = DockStyle.Fill;
        botonPdf.Margin = new Padding(4, 3, 0, 5);
        botonPdf.TabIndex = 3;
        botonPdf.Text = "E&xportar a PDF";
        botonPdf.Click += AlExportarPdf;
        botonPdf.Name = "botonPdf";
        //
        // tablaProducto
        //
        tablaProducto.Dock = DockStyle.Fill;
        tablaProducto.Margin = new Padding(0);
        tablaProducto.TabIndex = 4;
        tablaProducto.Visible = false;
        tablaProducto.Name = "tablaProducto";
        //
        // sinProducto
        //
        sinProducto.Dock = DockStyle.Fill;
        sinProducto.Margin = new Padding(0);
        sinProducto.TextAlign = ContentAlignment.MiddleCenter;
        sinProducto.TabIndex = 5;
        sinProducto.Text = "Aquí irán quedando los lotes terminados.";
        sinProducto.Name = "sinProducto";
        //
        // temporizador
        //
        temporizador.Interval = 50;
        temporizador.Tick += AlPasarElTiempo;
        //
        // VentanaPrincipal
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1264, 681);
        Controls.Add(marco);
        Font = new Font("Segoe UI", 9.75F);
        MinimumSize = new Size(1120, 640);
        Name = "VentanaPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BrewScada";
        cabeceraProducto.ResumeLayout(false);
        cabeceraProducto.PerformLayout();
        contenidoProducto.ResumeLayout(false);
        panelProducto.ResumeLayout(false);
        proceso.ResumeLayout(false);
        contenidoMateriales.ResumeLayout(false);
        panelMateriales.ResumeLayout(false);
        contenidoProduccion.ResumeLayout(false);
        panelProduccion.ResumeLayout(false);
        izquierda.ResumeLayout(false);
        contenidoAviso.ResumeLayout(false);
        contenidoAviso.PerformLayout();
        aviso.ResumeLayout(false);
        cabecera.ResumeLayout(false);
        cabecera.PerformLayout();
        marco.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)tablaProducto).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel marco;
    private TableLayoutPanel cabecera;
    private Rotulo conexion;
    private Rotulo relojPlanta;
    private Rotulo reloj;
    private Boton botonSalir;
    private Tarjeta aviso;
    private TableLayoutPanel contenidoAviso;
    private Rotulo textoAviso;
    private Boton botonReintentar;
    private TableLayoutPanel izquierda;
    private Tarjeta panelProduccion;
    private TableLayoutPanel contenidoProduccion;
    private Rotulo estado;
    private Rotulo detalle;
    private BarraAvance barraLote;
    private Rotulo serie;
    private BarraAvance barraSerie;
    private Boton botonEmpezar;
    private Boton botonPausar;
    private Boton botonTerminar;
    private Tarjeta panelMateriales;
    private TableLayoutPanel contenidoMateriales;
    private NivelMaterial nivelMalta;
    private NivelMaterial nivelAgua;
    private NivelMaterial nivelLupulo;
    private NivelMaterial nivelLevadura;
    private NivelMaterial nivelBotellas;
    private Rotulo materiales;
    private Boton botonReponer;
    private TableLayoutPanel proceso;
    private TarjetaEtapa etapaMolienda;
    private Flecha flechaCoccion;
    private TarjetaEtapa etapaCoccion;
    private Flecha flechaFermentacion;
    private TarjetaEtapa etapaFermentacion;
    private Flecha flechaEmbotellado;
    private TarjetaEtapa etapaEmbotellado;
    private Flecha flechaAlmacen;
    private Tarjeta panelProducto;
    private TableLayoutPanel contenidoProducto;
    private TableLayoutPanel cabeceraProducto;
    private Rotulo tituloProducto;
    private Rotulo totalProducto;
    private Boton botonVaciar;
    private Boton botonPdf;
    private TablaLotes tablaProducto;
    private Rotulo sinProducto;
    private System.Windows.Forms.Timer temporizador;
}
