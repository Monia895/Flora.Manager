using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FloraManager.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Admin,Opiekun")]
        public IActionResult CreatePlant()
        {
            return View();
        }

        [Authorize(Roles = "Admin,Opiekun")]
        public IActionResult EditPlant(int id)
        {
            ViewBag.PlantId = id;
            return View();
        }

        [Authorize]
        public IActionResult Details(int id)
        {
            ViewBag.PlantId = id;
            return View();
        }
    }
}