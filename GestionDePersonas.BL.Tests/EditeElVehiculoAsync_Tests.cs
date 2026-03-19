
using GestionDePersonas.Model;
using Moq;
using System.Threading.Tasks;
using Xunit;
namespace GestionDePersonas.BL.AdministradorDeVehiculos_Tests;
public class EditeElVehiculoAsync_Tests
{
    [Fact]
    [Trait("Funcionalidad", "EditeElVehiculoAsync")]
    [Trait("Escenario", "VehiculoExiste")]
    public async Task EditeElVehiculoAsync_VehiculoExiste_ModificaYActualiza()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        var vehiculoOriginal = new Vehiculo { Id = 10, Placa = "ABC123", Marca = "Toyota" };
        repoMock.Setup(r => r.ObtenerPorIdAsync(10)).ReturnsAsync(vehiculoOriginal);

        var admin = new AdministradorDeVehiculos(repoMock.Object);
        var vehiculoEditado = new Vehiculo { Id = 10, Placa = "XYZ789", Marca = "Honda" };

        await admin.EditeElVehiculoAsync(vehiculoEditado);

        Assert.Equal("XYZ789", vehiculoOriginal.Placa);
        Assert.Equal("Honda", vehiculoOriginal.Marca);
        repoMock.Verify(r => r.ActualizarAsync(vehiculoOriginal), Times.Once);
    }

    [Fact]
    [Trait("Funcionalidad", "EditeElVehiculoAsync")]
    [Trait("Escenario", "VehiculoNoExiste")]
    public async Task EditeElVehiculoAsync_VehiculoNoExiste_NoActualiza()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        repoMock.Setup(r => r.ObtenerPorIdAsync(99)).ReturnsAsync((Vehiculo?)null);

        var admin = new AdministradorDeVehiculos(repoMock.Object);
        var vehiculoEditado = new Vehiculo { Id = 99, Placa = "XYZ789", Marca = "Honda" };

        await admin.EditeElVehiculoAsync(vehiculoEditado);

        repoMock.Verify(r => r.ActualizarAsync(It.IsAny<Vehiculo>()), Times.Never);
    }

    [Fact]
    [Trait("Funcionalidad", "EditeElVehiculoAsync")]
    [Trait("Escenario", "VehiculoNulo")]
    public async Task EditeElVehiculoAsync_VehiculoNulo_LanzaExcepcion()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        var admin = new AdministradorDeVehiculos(repoMock.Object);

        await Assert.ThrowsAsync<System.NullReferenceException>(() => admin.EditeElVehiculoAsync(null!));
    }
}
