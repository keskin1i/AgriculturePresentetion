using DataAccessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace AgriculturePresentetion.Controllers
{
    public class AboutController : Controller
    {
        private readonly IAboutDal _aboutDal;

        public AboutController(IAboutDal aboutDal)
        {
            _aboutDal=aboutDal;
        }

        public IActionResult Index()
        {
            var values = _aboutDal.GetListAll();
            return View(values);
        }

        [HttpGet]
        public IActionResult UpdateAbout(int id)
        {
            var values = _aboutDal.GetById(id);
            return View(values);
        }

        [HttpPost]
        public IActionResult UpdateAbout(About about)
        {
            _aboutDal.Update(about);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult AddAbout()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddAbout(About about)
        {
            _aboutDal.Insert(about);
            return RedirectToAction("Index");
        }

        public IActionResult DeleteAbout(int id)
        {
            var values = _aboutDal.GetById(id);
            _aboutDal.Delete(values);
            return RedirectToAction("Index");
        }



    }
}
