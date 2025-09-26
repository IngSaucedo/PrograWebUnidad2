using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrograWebUnidad2.Models.Entities;
using PrograWebUnidad2.Models.ViewModels;

namespace PrograWebUnidad2.Controllers
{
    public class HomeController : Controller
    {
        // GET: HomeController
        public ActionResult Index()
        {
            MexicoContext context = new MexicoContext();
            var Query= context.Estados.Select(x => x.Nombre) 
                .OrderBy(x => x).ToList();
            IndexViewModel vm= new IndexViewModel();
            vm.Estados.AddRange(Query);
            return View(vm);
        }

    }
}
