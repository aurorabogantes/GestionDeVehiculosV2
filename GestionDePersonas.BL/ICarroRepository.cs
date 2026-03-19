using GestionDePersonas.Model;
namespace GestionDePersonas.BL
{
    public interface ICarroRepository
    {
        Task<Carro?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Carro>> ObtenerAsync();
        Task AgregarAsync(Carro carro);
        Task ActualizarAsync(Carro carro);
        Task EliminarAsync(int id);
        Task ActivarAsync(int id);
        Task DesActivarAsync(int id);
        Task<IEnumerable<Carro>> ObtenerActivosAsync();
        Task<IEnumerable<Carro>> ObtenerInActivosAsync();
    }
}
