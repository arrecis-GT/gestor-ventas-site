using Microsoft.AspNetCore.Mvc;

namespace GestorVentasSite.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
