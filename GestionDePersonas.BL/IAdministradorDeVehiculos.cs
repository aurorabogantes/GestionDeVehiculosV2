using GestionDePersonas.Model;

namespace GestionDePersonas.BL
{
  public interface IAdministradorDeVehiculos
    {
        Task ActiveAsync(int id);
        Task DesActiveAsync(int id);
        Task AgregueAsync(Vehiculo vehiculo);
        Task<IEnumerable<Vehiculo>> ObtengaLaListaAsync();
        Task<IEnumerable<Vehiculo>> ObtengaLaListaDeActivosAsync();
        Task<IEnumerable<Vehiculo>> ObtengaLaListaDeInActivosAsync();
        Task<Vehiculo?> ObtengaElVehiculoAsync(int id);
        Task EditeElVehiculoAsync(Vehiculo vehiculo);

    }
}
