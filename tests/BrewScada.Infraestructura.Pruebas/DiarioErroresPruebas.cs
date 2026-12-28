namespace BrewScada.Infraestructura.Pruebas;

public sealed class DiarioErroresPruebas : IDisposable
{
    private readonly DirectoryInfo _carpeta = Directory.CreateTempSubdirectory("brewscada-");

    public void Dispose() => _carpeta.Delete(recursive: true);

    [Fact]
    public void Apunta_donde_ha_pasado_y_los_detalles()
    {
        var diario = new DiarioErrores(Path.Combine(_carpeta.FullName, "nueva", "errores.log"), TimeProvider.System);
        diario.Anotar("Al guardar", new InvalidOperationException("primero"));
        diario.Anotar("Al exportar", new IOException("segundo"));
        var texto = File.ReadAllText(diario.Ruta);
        Assert.Contains("· Al guardar\nSystem.InvalidOperationException: primero", texto, StringComparison.Ordinal);
        Assert.Contains("· Al exportar\nSystem.IO.IOException: segundo", texto, StringComparison.Ordinal);
    }

    [Fact]
    public void No_crece_sin_fin()
    {
        var diario = new DiarioErrores(Path.Combine(_carpeta.FullName, "errores.log"), TimeProvider.System);
        File.WriteAllText(diario.Ruta, new string('x', 1_000_001));
        diario.Anotar("Al guardar", new InvalidOperationException("nuevo"));
        Assert.InRange(new FileInfo(diario.Ruta).Length, 1, 2000);
        Assert.Equal(1_000_001, new FileInfo(diario.Ruta + ".anterior").Length);
    }

    [Fact]
    public void Si_no_puede_escribir_no_estropea_nada() => new DiarioErrores(Path.Combine(_carpeta.FullName, "errores.log", "."), TimeProvider.System).Anotar("Al guardar", new InvalidOperationException());
}
