namespace BrewScada.Infraestructura.Pruebas;

public sealed class ConfiguracionPruebas : IDisposable
{
    private readonly DirectoryInfo _carpeta = Directory.CreateTempSubdirectory("brewscada-");

    public void Dispose() => _carpeta.Delete(recursive: true);

    [Fact]
    public void Sin_archivo_usa_el_MongoDB_de_este_ordenador() => Assert.Equal(new("mongodb://localhost:27017", "BrewScada"), Leer());

    [Fact]
    public void Lo_que_no_diga_el_archivo_se_queda_como_viene()
    {
        Escribir("""{ "MongoDB": { "BaseDatos": "Planta2" } }""");
        Assert.Equal(new("mongodb://localhost:27017", "Planta2"), Leer());
        Escribir("{}");
        Assert.Equal(Configuracion.PorDefecto, Leer());
    }

    [Fact]
    public void La_variable_de_entorno_manda_sobre_el_archivo()
    {
        Escribir("""{ "MongoDB": { "Conexion": "mongodb://otro:27017", "BaseDatos": "Planta2" } }""");
        Assert.Equal(new("mongodb://servidor:1234", "Planta2"), Leer("mongodb://servidor:1234"));
        Assert.Equal("mongodb://otro:27017", Leer("").Conexion);
    }

    [Fact]
    public void Si_el_archivo_esta_mal_escrito_dice_donde()
    {
        Escribir("{\n  \"MongoDB\": {\n    \"Conexion\": mongodb\n  }\n}");
        Assert.Equal("appsettings.json no está bien escrito, cerca de la línea 3.", Assert.Throws<InvalidDataException>(() => Leer()).Message);
    }

    [Fact]
    public void El_que_viene_con_el_programa_dice_lo_mismo_que_no_tener_ninguno()
    {
        var raiz = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(raiz.FullName, "BrewScada.slnx"))) raiz = raiz.Parent!;
        Assert.Equal(Configuracion.PorDefecto, Configuracion.Leer(Path.Combine(raiz.FullName, "src", "BrewScada.Escritorio"), null));
    }

    private Configuracion Leer(string? variable = null) => Configuracion.Leer(_carpeta.FullName, variable);

    private void Escribir(string contenido) => File.WriteAllText(Path.Combine(_carpeta.FullName, Configuracion.Archivo), contenido);
}
