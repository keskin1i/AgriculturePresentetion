using Microsoft.AspNetCore.Mvc;

namespace AgriculturePresentetion.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
