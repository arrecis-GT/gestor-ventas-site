using Microsoft.AspNetCore.Mvc;

namespace GestorVentasSite.Controllers
{
    public class Shopping : Controller
    {
        public IActionResult Cart()
        {
            return View();
        }
    }
}
