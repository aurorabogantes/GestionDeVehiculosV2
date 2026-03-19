using GestionDePersonas.BL;
using GestionDePersonas.Model;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
namespace GestionDePersonas.BL.AdministradorDeVehiculos_Tests;
public class ObtengaLaListaDeActivosAsync_Tests
{
    [Fact]
    [Trait("Funcionalidad", "ObtengaLaListaDeActivosAsync")]
    [Trait("Escenario", "RepoRetornaLista")]
    public async Task ObtengaLaListaDeActivosAsync_RepoRetornaLista_RetornaMismaLista()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        var listaEsperada = new List<Vehiculo> { new Vehiculo { Estado = Estado.Activo } };
        repoMock.Setup(r => r.ObtenerActivosAsync()).ReturnsAsync(listaEsperada);

        var admin = new AdministradorDeVehiculos(repoMock.Object);

        var resultado = await admin.ObtengaLaListaDeActivosAsync();

        Assert.Equal(listaEsperada, resultado);
    }

    [Fact]
    [Trait("Funcionalidad", "ObtengaLaListaDeActivosAsync")]
    [Trait("Escenario", "RepoRetornaNull")]
    public async Task ObtengaLaListaDeActivosAsync_RepoRetornaNull_RetornaNull()
    {
        var repoMock = new Mock<IVehiculoRepository>();
        repoMock.Setup(r => r.ObtenerActivosAsync()).ReturnsAsync((IEnumerable<Vehiculo>?)null);

        var admin = new AdministradorDeVehiculos(repoMock.Object);

        var resultado = await admin.ObtengaLaListaDeActivosAsync();

        Assert.Null(resultado);
    }
}
