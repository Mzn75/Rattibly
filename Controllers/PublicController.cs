using Microsoft.AspNetCore.Mvc;

namespace Rattibly.Controllers
{
    public class PublicController : Controller
    {
        public IActionResult Landing()
        {
            return View();
        }
    }
}
