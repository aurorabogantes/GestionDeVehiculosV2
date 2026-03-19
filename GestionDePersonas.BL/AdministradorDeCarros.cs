
using GestionDePersonas.BL;
using GestionDePersonas.Model;

namespace GestionDePersonas.BL
{
    public class AdministradorDeCarros : IAdministradorDeCarros
    {
        private readonly ICarroRepository _carroRepository;

        public AdministradorDeCarros(ICarroRepository carroRepository)
        {
            _carroRepository = carroRepository;
        }

        public async Task ActiveAsync(int id)
        {
            await _carroRepository.ActivarAsync(id);
        }

        public async Task DesActiveAsync(int id)
        {
            await _carroRepository.DesActivarAsync(id);
        }

        public async Task AgregueAsync(Carro Carro)
        {
            Carro.Estado = Estado.Activo;
            await _carroRepository.AgregarAsync(Carro);
        }

        public async Task<IEnumerable<Carro>> ObtengaLaListaAsync()
        {
            return await _carroRepository.ObtenerAsync();
        }

        public async Task<IEnumerable<Carro>> ObtengaLaListaDeActivosAsync()
        {
            return await _carroRepository.ObtenerActivosAsync();
        }

        public async Task<IEnumerable<Carro>> ObtengaLaListaDeInActivosAsync()
        {
            return await _carroRepository.ObtenerInActivosAsync();
        }

        public async Task<Carro?> ObtengaAsync(int id)
        {
            return await _carroRepository.ObtenerPorIdAsync(id);
        }

        public async Task EditeAsync(Carro Carro)
        {
            var laCarroAModificar = await _carroRepository.ObtenerPorIdAsync(Carro.Id);
            if (laCarroAModificar != null)
            {
                laCarroAModificar.Modelo = Carro.Modelo;
                laCarroAModificar.Placa = Carro.Placa;
                await _carroRepository.ActualizarAsync(laCarroAModificar);
            }
        }
    }
}