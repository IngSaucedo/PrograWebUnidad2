using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica_3.Models.Entities;
using Practica_3.Models.ViewModels;

namespace Practica_3.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
             MapaCurricularContext context = new MapaCurricularContext();
            IndexViewModel vm = new IndexViewModel();
            vm.Carreras = context.Carreras.OrderBy(x => x.Nombre)
                .Select(c => new IndexViewModel.CarreraModel
                {
                    Plan = c.Plan, Nombre = c.Nombre
                })
                 ;
            return View(vm);
        }
        public IActionResult Informacion(string id)
        {
            MapaCurricularContext context = new MapaCurricularContext();

            var vm = context.Carreras.Where(x => id == x.Plan).Select(x => new InformacionViewModel
            {
                Plan = x.Plan,
                Nombre = x.Nombre,
                Descripcion = x.Descripcion,
                Especialidad = x.Especialidad,
                Id = x.Id,

            }).FirstOrDefault();
            if(vm == null)
            {
                return RedirectToAction("Index");
            } 
            return View(vm);
        }
        public IActionResult MapaCurricular(string id)
        {
            MapaCurricularContext context = new();
            var vm = context.Carreras.Include(x => x.Materias).Where(x => id == x.Plan).
                Select(x => new MapaCurricularViewModel
                {
                    nombre = x.Nombre,
                    plan = x.Plan,
                    creditosTotales = x.Materias.Sum(m => m.Creditos),
                    Semestre= x.Materias.GroupBy(k => k.Semestre)
                    .Select(s => new SemestreModel
                    {
                        nombre = "Semestre " + s.Key,
                        materias = s.Select(y => new MateriaModel
                        {
                            clave = y.Clave,
                            nombre = y.Nombre,
                            TPC = $"{y.HorasTeoricas}-{y.HorasPracticas}-{y.Creditos}"
                        })
                    })
                }).FirstOrDefault();
            return View(vm);
        }

    }
}
