using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GestionDePersonas.UI.Controllers
{
    public class GestionDeVehiculosInActivosController(ServicioApi servicioApi) : Controller
    {
        
        readonly ServicioApi _servicioApi = servicioApi;
        // GET: GestionDeVehiculosInActivosController
        public async Task<ActionResult> Index()
        { 
          var listaDeInactivos = await  _servicioApi.ObtenerVehiculosInActivosAsync();
            return View(listaDeInactivos);
        }
    }
}
