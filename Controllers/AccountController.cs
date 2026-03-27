using Microsoft.AspNetCore.Mvc;

namespace TiendaWeb.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}