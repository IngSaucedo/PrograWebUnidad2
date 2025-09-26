using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica_2.Models.Entities;
using Practica_2.Models.ViewModels;

namespace Practica_2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            PresidentesContext context = new PresidentesContext();
            IndexViewModel viewModel = new IndexViewModel();
            var datos = context.Presidente.OrderBy(p => p.InicioGobierno).Select(p => new PresidenteViewModel
            {
                Id = p.Id,
                Nombre = p.Nombre,
                PeriodoGobierno = p.InicioGobierno.Year + "-"
                + (p.TerminoGobierno.HasValue ? p.TerminoGobierno.Value.Year : "")
            });
            viewModel.Presidentes.AddRange(datos);
            return View(viewModel);
        }
        public IActionResult Biografia(int id)
        {
        PresidentesContext context = new PresidentesContext();
            var datos = context.Presidente
                .Include(p => p.IdPartidoPoliticoNavigation)
                .Include(p => p.IdEstadoRepublicaNavigation)
                .Where(p => p.Id == id)
                .Select(p => new BiografiaViewModel
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    CiudadNacimiento = p.CiudadNacimiento,
                    EstadoRepublica = p.IdEstadoRepublicaNavigation != null ?
                    p.IdEstadoRepublicaNavigation.Nombre : "no disponible",
                    FechaFallecimiento = p.FechaFallecimiento.HasValue ? p.FechaFallecimiento.Value.ToShortDateString() : "Vivo",
                    FechaNacimiento = p.FechaNacimiento.HasValue ? p.FechaNacimiento.Value.ToShortDateString() : "",
                    InicioGobierno = p.InicioGobierno.ToShortDateString(),
                    TerminoGobierno = p.TerminoGobierno.HasValue ? p.TerminoGobierno.Value.ToShortDateString() : "Actualmente en el cargo",
                    IdPartidoPolitico = p.IdPartidoPoliticoNavigation == null ? "" : p.IdPartidoPoliticoNavigation.Nombre,
                    
                    Biografia = p.Biografia,
                    Ocupacion = p.Ocupacion,
                    }).FirstOrDefault();

            if(datos == null)
            {
                return RedirectToAction("Index");
            }
            return View(datos);
        }
    }
}
