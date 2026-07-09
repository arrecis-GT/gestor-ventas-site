using GestorVentasSite.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestorVentasSite.Controllers
{
    public class Shopping : Controller
    {

        private readonly IApiService _apiService;

        public Shopping(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Cart()
        {
            var clientes = await _apiService.ObtenerClientes();

            return View(clientes);
        }
    }
}
