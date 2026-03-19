using GestionDePersonas.Model;

namespace GestionDePersonas.BL
{
  public interface IAdministradorDeCarros
    {
        Task ActiveAsync(int id);
        Task DesActiveAsync(int id);
        Task AgregueAsync(Carro carro);
        Task<IEnumerable<Carro>> ObtengaLaListaAsync();
        Task<IEnumerable<Carro>> ObtengaLaListaDeActivosAsync();
        Task<IEnumerable<Carro>> ObtengaLaListaDeInActivosAsync();
        Task<Carro?> ObtengaAsync(int id);
        Task EditeAsync(Carro persona);

    }
}
