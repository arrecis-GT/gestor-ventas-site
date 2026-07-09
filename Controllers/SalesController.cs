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
    }
}
