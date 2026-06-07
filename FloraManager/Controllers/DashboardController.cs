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

        // Zwraca widok formularza dodawania rośliny
        [Authorize(Roles = "Admin,Opiekun")]
        public IActionResult CreatePlant()
        {
            return View();
        }

        // Zwraca widok formularza edycji rośliny
        [Authorize(Roles = "Admin,Opiekun")]
        public IActionResult EditPlant(int id)
        {
            ViewBag.PlantId = id;
            return View();
        }

        // Zwraca widok szczegółów rośliny
        [Authorize]
        public IActionResult Details(int id)
        {
            ViewBag.PlantId = id;
            return View();
        }
    }
}