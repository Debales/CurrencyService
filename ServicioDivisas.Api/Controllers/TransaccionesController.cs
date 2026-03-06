using Microsoft.AspNetCore.Mvc;
using ServicioDivisas.Aplicacion.Servicios;

namespace ServicioDivisas.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransaccionesController : ControllerBase
    {
        private readonly IServicioTransacciones _servicioTransacciones;
        private readonly ILogger<TransaccionesController> _logger;

        public TransaccionesController(
            IServicioTransacciones servicioTransacciones,
            ILogger<TransaccionesController> logger)
        {
            _servicioTransacciones = servicioTransacciones;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            try
            {
                var resultado = await _servicioTransacciones.ObtenerTodasAsync();
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las transacciones.");
                return StatusCode(500);
            }
        }

        [HttpGet("{sku}/eur")]
        public async Task<IActionResult> ObtenerPorSkuEnEur(string sku)
        {
            try
            {
                var resultado = await _servicioTransacciones.ObtenerPorSkuEnEurAsync(sku);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener las transacciones del SKU {Sku}.", sku);
                return StatusCode(500);
            }
        }
    }
}