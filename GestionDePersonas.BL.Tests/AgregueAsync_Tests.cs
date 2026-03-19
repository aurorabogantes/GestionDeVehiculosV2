    using GestionDePersonas.BL;
using GestionDePersonas.Model;
using Moq;
using System.Threading.Tasks;
using Xunit;
namespace GestionDePersonas.BL.AdministradorDeVehiculos_Tests;
public class AgregueAsync_Tests
{
    [Fact]
    [Trait("Funcionalidad", "AgregueAsync")]
    [Trait("Escenario", "VehiculoValido")]
    public async Task AgregueAsync_VehiculoValido_EstableceEstadoActivoYLlamaAgregarAsync()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        var admin = new AdministradorDeVehiculos(repoMock.Object);
        var vehiculo = new Vehiculo();

        await admin.AgregueAsync(vehiculo);

        Assert.Equal(Estado.Activo, vehiculo.Estado);
        repoMock.Verify(r => r.AgregarAsync(vehiculo), Times.Once);
    }

    [Fact]
    [Trait("Funcionalidad", "AgregueAsync")]
    [Trait("Escenario", "VehiculoNulo")]
    public async Task AgregueAsync_VehiculoNulo_LanzaExcepcion()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        var admin = new AdministradorDeVehiculos(repoMock.Object);

        await Assert.ThrowsAsync<System.NullReferenceException>(() => admin.AgregueAsync(null!));
    }
}
