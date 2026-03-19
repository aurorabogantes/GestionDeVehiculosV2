using GestionDePersonas.Model;

namespace GestionDePersonas.BL
{
    public class AdministradorDeVehiculos : IAdministradorDeVehiculos
    {
        private readonly IVehiculoRepository _vehiculoRepository;

        public AdministradorDeVehiculos(IVehiculoRepository vehiculoRepository)
        {
            _vehiculoRepository = vehiculoRepository;
        }

        public async Task ActiveAsync(int id)
        {
            await _vehiculoRepository.ActivarAsync(id);
        }

        public async Task DesActiveAsync(int id)
        {
            await _vehiculoRepository.DesActivarAsync(id);
        }

        public async Task AgregueAsync(Vehiculo vehiculo)
        {
            vehiculo.Estado = Estado.Activo;
            await _vehiculoRepository.AgregarAsync(vehiculo);
        }

        public async Task<IEnumerable<Vehiculo>> ObtengaLaListaAsync()
        {
            return await _vehiculoRepository.ObtenerAsync();
        }

        public async Task<IEnumerable<Vehiculo>> ObtengaLaListaDeActivosAsync()
        {
            return await _vehiculoRepository.ObtenerActivosAsync();
        }

        public async Task<IEnumerable<Vehiculo>> ObtengaLaListaDeInActivosAsync()
        {
            return await _vehiculoRepository.ObtenerInActivosAsync();
        }

        public async Task<Vehiculo?> ObtengaElVehiculoAsync(int id)
        {
            return await _vehiculoRepository.ObtenerPorIdAsync(id);
        }

        public async Task EditeElVehiculoAsync(Vehiculo vehiculo)
        {
            var elVehiculoAModificar = await _vehiculoRepository.ObtenerPorIdAsync(vehiculo.Id);
            if (elVehiculoAModificar != null)
            {
                elVehiculoAModificar.Placa = vehiculo.Placa;
                elVehiculoAModificar.Marca = vehiculo.Marca;
                elVehiculoAModificar.Modelo = vehiculo.Modelo;
                elVehiculoAModificar.Anio = vehiculo.Anio;
                elVehiculoAModificar.Color = vehiculo.Color;
                elVehiculoAModificar.Estado = vehiculo.Estado;
                await _vehiculoRepository.ActualizarAsync(elVehiculoAModificar);
            }
        }
    }
}
