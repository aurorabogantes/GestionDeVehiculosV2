using GestionDePersonas.Model;
using Newtonsoft.Json;

namespace GestionDePersonas.UI
{
    public class ServicioApi
    {
        private readonly IHttpClientFactory _httpClientFactory;
       
        public ServicioApi(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<Vehiculo>> ObtenerVehiculosAsync()
        {
            var client = _httpClientFactory.CreateClient("VehiculosApi");
            var response = await client.GetAsync("api/ServicioDeVehiculos/ObtengaLaLista");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Vehiculo>>(result) ?? [];
            return lista;
        }

        public async Task<List<Vehiculo>> ObtenerVehiculosActivosAsync()
        {
            var client = _httpClientFactory.CreateClient("VehiculosApi");
            var response = await client.GetAsync("api/ServicioDeVehiculos/ObtengaLaListaDeActivos");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Vehiculo>>(result) ?? [];
            return lista;
        }

        internal async Task<List<Vehiculo>> ObtenerVehiculosInActivosAsync()
        {
            var client = _httpClientFactory.CreateClient("VehiculosApi");
            var response = await client.GetAsync("api/ServicioDeVehiculos/ObtengaLaListaDeInActivos");
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var lista = JsonConvert.DeserializeObject<List<Vehiculo>>(result) ?? [];
            return lista;
        }

        public async Task<Vehiculo?> ObtenerVehiculoPorIdAsync(int id)
        {
            var client = _httpClientFactory.CreateClient("VehiculosApi");
            var response = await client.GetAsync($"api/ServicioDeVehiculos/ObtengaElVehiculo?id={id}");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                var vehiculo = JsonConvert.DeserializeObject<Vehiculo>(result);
                return vehiculo;
            }
            return null;
        }

        public async Task AgregarVehiculoAsync(Vehiculo vehiculo)
        {
            var client = _httpClientFactory.CreateClient("VehiculosApi");
            var json = JsonConvert.SerializeObject(vehiculo);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/ServicioDeVehiculos/Agregue", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task EditarVehiculoAsync(Vehiculo vehiculo)
        {
            var client = _httpClientFactory.CreateClient("VehiculosApi");
            var json = JsonConvert.SerializeObject(vehiculo);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync("api/ServicioDeVehiculos/EditeElVehiculo", content);
            response.EnsureSuccessStatusCode();
        }
    }
}
