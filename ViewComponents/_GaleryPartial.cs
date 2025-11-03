using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace AgriculturePresentetion.ViewComponents
{
    public class _GaleryPartial : ViewComponent
    {
        private readonly IImageService _imageService;
        public IViewComponentResult Invoke()
        {
            var values = _imageService.GetListAll();
            return View(values);
        }
    }
}
