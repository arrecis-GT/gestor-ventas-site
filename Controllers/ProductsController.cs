using Microsoft.AspNetCore.Mvc;

namespace GestorVentasSite.Controllers
{
    public class ProductsController : Controller
    {
        [Route("Home/Products")]
        [HttpGet]
        public IActionResult Index()
        {
            return View("Products");
        }
    }
}
