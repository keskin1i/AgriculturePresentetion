using AgriculturePresentetion.Models;
using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;

namespace AgriculturePresentetion.Controllers
{
    public class SeviceController : Controller
    {
        private readonly IServiceService _serviceService;

        public SeviceController(IServiceService serviceService)
        {
            _serviceService = serviceService;
        }

        public IActionResult Index()
        {
            var values = _serviceService.GetListAll();
            return View(values);
        }

        [HttpGet]
        public IActionResult AddService()
        {
            
            return View(new ServiceAddViewModel());
        }

        [HttpPost]
        public IActionResult AddService(ServiceAddViewModel model)
        {
            if (ModelState.IsValid)
            {
                _serviceService.Insert(new Service()
                    {
                    ServiceTitle = model.ServiceTitle,
                        ServiceDescription = model.ServiceDescription,
                        ServiceImage = model.ServiceImage,

                    });
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public IActionResult DeleteService(int id)
        {
            var values = _serviceService.GetById(id);
            _serviceService.Delete(values);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateService(int id)
        {
            var values = _serviceService.GetById(id);         
            return View(values);
        }

        [HttpPost]
        public IActionResult UpdateService(Service service)
        {
           _serviceService.Update(service);
            return RedirectToAction("Index");
        }




        }
    }

