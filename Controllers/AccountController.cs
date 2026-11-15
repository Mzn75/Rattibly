using Microsoft.AspNetCore.Mvc;

namespace Rattibly.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
    }
}
