using Microsoft.AspNetCore.Mvc;

namespace Practica_5___Tarea.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Civilizaciones()
        {
            return View();
        }
        public IActionResult Dioses()
        {
            return View();
        }
    }
}
