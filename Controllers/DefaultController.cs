using BusinessLayer.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.EntityFramework;
using Microsoft.AspNetCore.Mvc;

namespace AgriculturePresentetion.Controllers
{
    public class DefaultController : Controller
    {
       ServiceMenager ServiceMenager = new ServiceMenager(new EfService());
        public IActionResult Index()
        {
            var values = ServiceMenager.GetListAll();
            return View(values);
        }
    }
}
