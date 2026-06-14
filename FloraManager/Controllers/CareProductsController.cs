using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FloraManager.Controllers
{
    [Authorize]
    public class CareProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}