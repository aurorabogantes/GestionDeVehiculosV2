using GestionDePersonas.BL;
using GestionDePersonas.Model;
using Microsoft.AspNetCore.Mvc;

namespace GestionDePersonas.SI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicioDeVehiculosController : ControllerBase
    {
        private readonly IAdministradorDeVehiculos _admin;

        public ServicioDeVehiculosController(IAdministradorDeVehiculos admin)
        {
            _admin = admin;
        }

        [HttpGet("ObtengaLaLista")]
        public async Task<ActionResult<IEnumerable<Vehiculo>>> ObtengaLaLista()
        {
            var lista = await _admin.ObtengaLaListaAsync();
            return Ok(lista);
        }

        [HttpGet("ObtengaLaListaDeActivos")]
        public async Task<ActionResult<IEnumerable<Vehiculo>>> ObtengaLaListaDeActivos()
        {
            var lista = await _admin.ObtengaLaListaDeActivosAsync();
            return Ok(lista);
        }

        [HttpGet("ObtengaLaListaDeInActivos")]
        public async Task<ActionResult<IEnumerable<Vehiculo>>> ObtengaLaListaDeInActivos()
        {
            var lista = await _admin.ObtengaLaListaDeInActivosAsync();
            return Ok(lista);
        }

        [HttpGet("ObtengaElVehiculo")]
        public async Task<ActionResult<Vehiculo>> ObtengaElVehiculo(int id)
        {
            var vehiculo = await _admin.ObtengaElVehiculoAsync(id);
            if (vehiculo == null)
                return NotFound();
            return Ok(vehiculo);
        }

        [HttpPost("Agregue")]
        public async Task<IActionResult> Agregue([FromBody] Vehiculo vehiculo)
        {
            await _admin.AgregueAsync(vehiculo);
            return Ok();
        }

        [HttpPut("EditeElVehiculo")]
        public async Task<IActionResult> EditeElVehiculo([FromBody] Vehiculo vehiculo)
        {
            await _admin.EditeElVehiculoAsync(vehiculo);
            return Ok();
        }

        [HttpPut("Active")]
        public async Task<IActionResult> Active(int id)
        {
            await _admin.ActiveAsync(id);
            return Ok();
        }

        [HttpPut("DesActive")]
        public async Task<IActionResult> DesActive(int id)
        {
            await _admin.DesActiveAsync(id);
            return Ok();
        }
    }
}
