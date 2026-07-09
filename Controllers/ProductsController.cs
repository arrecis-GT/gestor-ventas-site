using Microsoft.AspNetCore.Mvc;

namespace GestorVentasSite.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
