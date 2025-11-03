using Microsoft.AspNetCore.Mvc;

namespace AgriculturePresentetion.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
