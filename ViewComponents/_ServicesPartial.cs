using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace AgriculturePresentetion.ViewComponents
{
    public class _ServicesPartial : ViewComponent
    {
        private readonly IServiceService _serviceService;

        public _ServicesPartial(IServiceService serviceService)
        {
            _serviceService=serviceService;
        }

        public IViewComponentResult Invoke()
        {
            var values = _serviceService.GetListAll();
            return View(values);
        }
    }
}
