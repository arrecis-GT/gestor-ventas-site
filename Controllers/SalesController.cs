using Microsoft.AspNetCore.Mvc;

namespace GestorVentasSite.Controllers
{
    public class SalesController : Controller
    {
        public IActionResult List()
        {
            return View("Sales");
        }
    }
}
