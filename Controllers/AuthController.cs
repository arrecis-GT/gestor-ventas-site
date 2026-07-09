using Microsoft.AspNetCore.Mvc;

namespace GestorVentasSite.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult LoginView()
        {
            return View("Login");
        }

        [HttpPost]
        public IActionResult Login(string user, string password)
        {
            return Redirect("/Home/Products");
        }
    }
}
