using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Configuration;
using System.Text;

namespace GestionDePersonas.UI.Controllers
{
    public class GestionDeVehiculosController(ServicioApi servicioApis, IConfiguration configuration) : Controller
    {
        private readonly ServicioApi _servicioApis = servicioApis;
        private const string apiKey = "123456";
        readonly string urlBase = configuration.GetSection("VehiculosApi").GetValue<string>("BaseUrl");

        // GET: GestionDeVehiculosController
        public async Task<IActionResult> Index(string placa)
        {
            List<Model.Vehiculo> lista;

          

            try
            {

                lista = await _servicioApis.ObtenerVehiculosAsync();
                ViewData["ProblemasAlConsultar"] = false;
            }
            catch (Exception ex)
            {
                lista = new List<Model.Vehiculo>();
                ViewData["ProblemasAlConsultar"] = true;
            }




            if (placa is null)
            {
                return View(lista);

            }

            
            else
            {
                List<Model.Vehiculo> listaFiltrada;
                listaFiltrada = lista.Where(x => x.Placa.Contains(placa)).ToList();
                return View(listaFiltrada);
            }
        }


  

        // GET: GestionDeVehiculosController/Details/5
        public async Task<IActionResult> Details(int id)
        {

            Model.Vehiculo vehiculo;

            try
            {
                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-API-KEY", apiKey); 

                httpClient.BaseAddress = new Uri(urlBase);
                var response = await httpClient.GetAsync($"api/ServicioDeVehiculos/ObtengaElVehiculo?id={id}");
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                vehiculo = JsonConvert.DeserializeObject<Model.Vehiculo>(result);
                return View(vehiculo);
            }
            catch (Exception ex)
            {

                return View(); ;
            }

            
        }

      


        // GET: GestionDeVehiculosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: GestionDeVehiculosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Model.Vehiculo vehiculo)
        {
            try
            {

                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-API-KEY", apiKey);

                httpClient.BaseAddress = new Uri(urlBase);
                var json = JsonConvert.SerializeObject(vehiculo);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpClient.PostAsync("api/ServicioDeVehiculos/Agregue", content).Result;
                        
                ViewData["ProblemasAlInsertar"] = false;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewData["ProblemasAlInsertar"] = true;
                return View();
            }
        }

 
        
        
        // GET: GestionDeVehiculosController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            Model.Vehiculo vehiculo;

            try
            {
                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-API-KEY", apiKey);

                httpClient.BaseAddress = new Uri(urlBase);
                var response = await httpClient.GetAsync($"api/ServicioDeVehiculos/ObtengaElVehiculo?id={id}");
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                vehiculo = JsonConvert.DeserializeObject<Model.Vehiculo>(result);
                return View(vehiculo);
            }
            catch (Exception ex)
            {

                return View(); ;
            }

        }

        // POST: GestionDeVehiculosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Model.Vehiculo vehiculo)
        {
            try
            {
                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-API-KEY", apiKey);

                httpClient.BaseAddress = new Uri(urlBase);

                var json = JsonConvert.SerializeObject(vehiculo);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = httpClient.PutAsync("api/ServicioDeVehiculos/EditeElVehiculo", content).Result;
                response.EnsureSuccessStatusCode();

                ViewData["ProblemasAlEditar"] = false;
               
                        
                    
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewData["ProblemasAlEditar"] = true;
                return View();
            }
        }

       
        public ActionResult Activar(int id)
        {
           var httpClient = new HttpClient();
           httpClient.DefaultRequestHeaders.Add("X-API-KEY", apiKey);


            try
            {
                httpClient.BaseAddress = new Uri(urlBase);
                var response = httpClient.PutAsync($"api/ServicioDeVehiculos/Active?id={id}", null).Result;
                response.EnsureSuccessStatusCode();
                ViewData["ProblemasAlActivar"] = false;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewData["ProblemasAlActivar"] = true;
                return RedirectToAction(nameof(Index));
            }

           
        }
        public ActionResult DesActivar(int id)
        {
            var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-API-KEY", apiKey);


            try
            {
                httpClient.BaseAddress = new Uri(urlBase);
                var response = httpClient.PutAsync($"api/ServicioDeVehiculos/DesActive?id={id}", null).Result;
                response.EnsureSuccessStatusCode();
                ViewData["ProblemasAlDesActivar"] = false;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewData["ProblemasAlDesActivar"] = true;
                return RedirectToAction(nameof(Index));
            }
        }




    }
}
