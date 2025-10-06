using Microsoft.AspNetCore.Mvc;

namespace AgriculturePresentetion.ViewComponents
{
    public class _NavbarPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
