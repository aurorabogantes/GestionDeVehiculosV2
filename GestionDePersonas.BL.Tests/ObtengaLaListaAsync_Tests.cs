using GestionDePersonas.Model;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
namespace GestionDePersonas.BL.AdministradorDeVehiculos_Tests;
public class ObtengaLaListaAsync_Tests
{
    [Fact]
    [Trait("Funcionalidad", "ObtengaLaListaAsync")]
    [Trait("Escenario", "RepoRetornaLista")]
    public async Task ObtengaLaListaAsync_RepoRetornaLista_RetornaMismaLista()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        var listaEsperada = new List<Vehiculo> { new Vehiculo { Id = 1 }, new Vehiculo { Id = 2 } };
        repoMock.Setup(r => r.ObtenerAsync()).ReturnsAsync(listaEsperada);

        var admin = new AdministradorDeVehiculos(repoMock.Object);

        var resultado = await admin.ObtengaLaListaAsync();

        Assert.Equal(listaEsperada, resultado);
    }

    [Fact]
    [Trait("Funcionalidad", "ObtengaLaListaAsync")]
    [Trait("Escenario", "RepoRetornaNull")]
    public async Task ObtengaLaListaAsync_RepoRetornaNull_RetornaNull()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        repoMock.Setup(r => r.ObtenerAsync()).ReturnsAsync((IEnumerable<Vehiculo>?)null);

        var admin = new AdministradorDeVehiculos(repoMock.Object);

        var resultado = await admin.ObtengaLaListaAsync();

        Assert.Null(resultado);
    }
}
