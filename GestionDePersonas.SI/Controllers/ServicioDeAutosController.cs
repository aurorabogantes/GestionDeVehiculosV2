using GestionDePersonas.BL;
using GestionDePersonas.Model;
using Microsoft.AspNetCore.Mvc;

namespace GestionDePersonas.SI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicioDeAutosController : ControllerBase
    {
        private readonly IAdministradorDeCarros _admin;

        public ServicioDeAutosController(IAdministradorDeCarros admin)
        {
            _admin = admin;
        }

        [HttpGet("ObtengaLaLista")]
        public async Task<ActionResult<IEnumerable<Carro>>> ObtengaLaLista()
        {
            var lista = await _admin.ObtengaLaListaAsync();
            return Ok(lista);
        }

        [HttpGet("ObtengaLaListaDeActivos")]
        public async Task<ActionResult<IEnumerable<Carro>>> ObtengaLaListaDeActivos()
        {
            var lista = await _admin.ObtengaLaListaDeActivosAsync();
            return Ok(lista);
        }

        [HttpGet("ObtengaLaListaDeInActivos")]
        public async Task<ActionResult<IEnumerable<Carro>>> ObtengaLaListaDeInActivos()
        {
            var lista = await _admin.ObtengaLaListaDeInActivosAsync();
            return Ok(lista);
        }

        [HttpGet("Obtenga")]
        public async Task<ActionResult<Carro>> ObtengaLaCarro(int id)
        {
            var Carro = await _admin.ObtengaAsync(id);
            if (Carro == null)
                return NotFound();
            return Ok(Carro);
        }

        [HttpPost("Agregue")]
        public async Task<IActionResult> Agregue([FromBody] Carro Carro)
        {
            await _admin.AgregueAsync(Carro);
            return Ok();
        }

        [HttpPut("EditeLaCarro")]
        public async Task<IActionResult> EditeLaCarro([FromBody] Carro Carro)
        {
            await _admin.EditeAsync(Carro);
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