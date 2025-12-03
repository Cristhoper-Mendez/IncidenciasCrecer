using IncidenciasCrecer.Entidades.Modelos;
using IncidenciasCrecer.Negocio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IncidenciasCrecer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidenciasController : ControllerBase
    {
        private readonly IncidenciaBLL _bll;

        public IncidenciasController(IncidenciaBLL bll)
        {
            _bll = bll;
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Incidencia request)
        {
            try
            {
                var id = await _bll.CrearIncidencia(request, 7655);
                return Ok(new { Mensaje = "Incidencia creada" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}
