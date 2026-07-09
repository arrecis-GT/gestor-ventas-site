using GestorVentasSite.Models;
using GestorVentasSite.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestorVentasSite.Controllers
{
    public class SalesController : Controller
    {
        private readonly IApiService _apiService;

        public SalesController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [Route("Sales/List")]
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var ventas = await _apiService.ObtenerVentas();
            return View("Sales", ventas);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarVenta([FromBody] RegistrarVentaDto payload)
        {
            if (payload == null || !payload.Detalle.Any())
            {
                return BadRequest(new { success = false, message = "El carrito está vacio." });
            }

            var exito = await _apiService.RegistrarVenta(payload);

            if (exito)
            {
                return Ok(new { success = true });
            }

            return StatusCode(500, new { success = false, message = "Error al registrar venta." });
        }
    }
}
