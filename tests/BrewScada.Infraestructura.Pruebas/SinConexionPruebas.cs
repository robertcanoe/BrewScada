using BrewScada.Infraestructura.Mongo;
using MongoDB.Driver;

namespace BrewScada.Infraestructura.Pruebas;

public class SinConexionPruebas
{
    [Fact]
    public async Task Si_no_hay_ningun_servidor_lo_dice_y_no_espera_medio_minuto()
    {
        using var registro = new RegistroMongo(new("mongodb://usuario:secreta@localhost:1/?serverSelectionTimeoutMS=300", "Nada"));
        var error = await Assert.ThrowsAnyAsync<Exception>(() => registro.CargarAsync(TestContext.Current.CancellationToken));
        Assert.Equal("MongoDB no responde. ¿Está instalado y en marcha?", ErroresMongo.Explicar(error));
        Assert.Equal("localhost:1", registro.Donde);
        Assert.DoesNotContain("secreta", error.ToString(), StringComparison.Ordinal);
    }

    /// <summary>El error de MongoDB repite la dirección. No puede llegar al diario de errores con la contraseña dentro.</summary>
    [Theory]
    [InlineData("localhost:27017")]
    [InlineData("mongodb://usuario:secre@ta@servidor:27017")]
    [InlineData("mongodb://usuario:secreta@servidor:puerto")]
    public void Si_la_direccion_esta_mal_escrita_lo_dice_sin_repetirla(string conexion)
    {
        var error = Assert.ThrowsAny<Exception>(() => new RegistroMongo(new(conexion, "Nada")));
        Assert.Equal("La dirección de MongoDB no está bien escrita.", ErroresMongo.Explicar(error));
        Assert.DoesNotContain("secre", error.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void Lo_que_no_conoce_lo_cuenta_tal_cual() =>
        Assert.Equal("MongoDB ha dado un error: el disco está lleno", ErroresMongo.Explicar(new MongoException("el disco está lleno")));
}
