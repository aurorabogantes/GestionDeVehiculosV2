using GestionDePersonas.Model;
namespace GestionDePersonas.BL
{
    public interface IVehiculoRepository
    {
        Task<Vehiculo?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Vehiculo>> ObtenerAsync();
        Task AgregarAsync(Vehiculo vehiculo);
        Task ActualizarAsync(Vehiculo vehiculo);
        Task EliminarAsync(int id);
        Task ActivarAsync(int id);
        Task DesActivarAsync(int id);
        Task<IEnumerable<Vehiculo>> ObtenerActivosAsync();
        Task<IEnumerable<Vehiculo>> ObtenerInActivosAsync();
    }
}
