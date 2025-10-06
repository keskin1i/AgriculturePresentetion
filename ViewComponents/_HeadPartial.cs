using Microsoft.AspNetCore.Mvc;

namespace AgriculturePresentetion.ViewComponents
{
    public class _HeadPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
