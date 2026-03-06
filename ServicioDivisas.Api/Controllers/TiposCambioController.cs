using Microsoft.AspNetCore.Mvc;
using ServicioDivisas.Aplicacion.Servicios;

namespace ServicioDivisas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TiposCambioController : ControllerBase
    {
        private readonly IServicioTransacciones _servicioTransacciones;
        private readonly ILogger<TiposCambioController> _logger;

        public TiposCambioController(
            IServicioTransacciones servicioTransacciones,
            ILogger<TiposCambioController> logger)
        {
            _servicioTransacciones = servicioTransacciones;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            try
            {
                var resultado = await _servicioTransacciones.ObtenerTodosLosTiposCambioAsync();
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener los tipos de cambio.");
                return StatusCode(500);
            }
        }
    }
}