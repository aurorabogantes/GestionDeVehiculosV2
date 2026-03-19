using GestionDePersonas.BL;
using GestionDePersonas.Model;
using Moq;
using System.Threading.Tasks;
using Xunit;
namespace GestionDePersonas.BL.AdministradorDeVehiculos_Tests;
public class ObtengaElVehiculoAsync_Tests
{
    [Fact]
    [Trait("Funcionalidad", "ObtengaElVehiculoAsync")]
    [Trait("Escenario", "IdValido")]
    public async Task ObtengaElVehiculoAsync_IdValido_RepoRetornaVehiculo()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        var vehiculoEsperado = new Vehiculo { Id = 5 };
        repoMock.Setup(r => r.ObtenerPorIdAsync(5)).ReturnsAsync(vehiculoEsperado);

        var admin = new AdministradorDeVehiculos(repoMock.Object);

        var resultado = await admin.ObtengaElVehiculoAsync(5);

        Assert.Equal(vehiculoEsperado, resultado);
    }

    [Fact]
    [Trait("Funcionalidad", "ObtengaElVehiculoAsync")]
    [Trait("Escenario", "IdNoExiste")]
    public async Task ObtengaElVehiculoAsync_IdNoExiste_RepoRetornaNull()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        repoMock.Setup(r => r.ObtenerPorIdAsync(99)).ReturnsAsync((Vehiculo?)null);

        var admin = new AdministradorDeVehiculos(repoMock.Object);

        var resultado = await admin.ObtengaElVehiculoAsync(99);

        Assert.Null(resultado);
    }
}
