using BrewScada.Dominio;

namespace BrewScada.Aplicacion;

/// <summary>No guarda nada. Sirve para usar la planta sin base de datos.</summary>
public sealed class RegistroEnMemoria : IRegistroPlanta
{
    public string Donde => "";

    public Task<DatosPlanta> CargarAsync(CancellationToken cancelacion = default) => Task.FromResult(DatosPlanta.Nueva);

    public Task GuardarLoteAsync(Lote lote, CancellationToken cancelacion = default) => Task.CompletedTask;

    public Task GuardarAlmacenAsync(Almacen almacen, CancellationToken cancelacion = default) => Task.CompletedTask;

    public Task VaciarProductoAsync(CancellationToken cancelacion = default) => Task.CompletedTask;
}
