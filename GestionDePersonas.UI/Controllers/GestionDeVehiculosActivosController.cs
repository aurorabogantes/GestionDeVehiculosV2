using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;
namespace GestionDePersonas.UI.Controllers
{
    public class GestionDeVehiculosActivosController(ServicioApi servicioApis) : Controller
    {
        private readonly ServicioApi _servicioApis = servicioApis;
        public async Task<IActionResult> Index()
        {
            List<Model.Vehiculo> lista;
            try
            {         
                lista = await _servicioApis.ObtenerVehiculosActivosAsync();
                ViewData["ProblemasAlConsultar"] = false;
                return View(lista);
            }
            catch 
            {
                lista = [];
                ViewData["ProblemasAlConsultar"] = true;
                return View(lista);
            }
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Model.Vehiculo vehiculo)
        {
            try
            {
                await  _servicioApis.AgregarVehiculoAsync(vehiculo);
                ViewData["ProblemasAlInsertar"] = false;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewData["ProblemasAlInsertar"] = true;
                return View();
            }
        }


        public async Task<IActionResult> Edit(int id)
        {
            Model.Vehiculo vehiculo;

            try
            {
                vehiculo = await _servicioApis.ObtenerVehiculoPorIdAsync(id);
                return View(vehiculo);
            }
            catch (Exception ex)
            {

                return View(); ;
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Model.Vehiculo vehiculo)
        {
            try
            {
                await _servicioApis.EditarVehiculoAsync(vehiculo);
                ViewData["ProblemasAlEditar"] = false;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewData["ProblemasAlEditar"] = true;
                return View();
            }
        }


       
    }


}
