using BusinessLayer.Abstract;
using BusinessLayer.ValidationRules;
using Microsoft.AspNetCore.Mvc;

namespace AgriculturePresentetion.Controllers
{
    public class TeamController : Controller
    {
        private readonly ITeamService _teamService;

        public TeamController(ITeamService teamService)
        {
            _teamService = teamService;
        }

        public IActionResult Index()
        {
           var values =  _teamService.GetListAll();
            return View(values);
        }

        public IActionResult DeleteTeam(int id)
        {
            var values = _teamService.GetById(id);
            _teamService.Delete(values);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateTeam(int id)
        {
            var values = _teamService.GetById(id);
            return View(values);
        }

        [HttpPost]
        public IActionResult UpdateTeam(EntityLayer.Concrete.Team team)
        {
            _teamService.Update(team);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult AddTeam()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddTeam(EntityLayer.Concrete.Team team)
        {
            TeamValidator validationRules = new TeamValidator();
            var result = validationRules.Validate(team);

            if (result.IsValid)
            {
                _teamService.Insert(team);
                return RedirectToAction("Index");
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(item.PropertyName, item.ErrorMessage);
                }

            }
            return View();
        }

    }
}
