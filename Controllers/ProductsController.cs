using GestorVentasSite.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestorVentasSite.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IApiService _apiService;

        public ProductsController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [Route("Home/Products")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var listaProductos = await _apiService.ObtenerProductos();

            return View("Products", listaProductos);
        }
    }
}
