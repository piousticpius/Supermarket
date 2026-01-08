using Microsoft.AspNetCore.Mvc;

namespace Supermarket.API.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
