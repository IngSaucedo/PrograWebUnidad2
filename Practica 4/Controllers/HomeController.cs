using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practica_4.Models.Entities;
using Practica_4.Models.ViewModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica_4.Controllers
{
    public class HomeController : Controller
    {
        NeatBurgerContext context = new NeatBurgerContext();
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Promociones(string? id) //id = nombre de la Hamburguesa
        {
     
         
          PromocionesViewModel vm = null!;
            var nombresPromociones = context.Menu
                .Where(m => m.PrecioPromocion != null)
                .Select(m => m.Nombre)
                .ToArray();
            if (id == null)
            {

               vm = context.Menu
                    .Where(m => m.PrecioPromocion != null)
                    .Select(m => new PromocionesViewModel
                    {
                        Id = m.Id,
                        Nombre = m.Nombre,
                        Descripción = m.Descripción,
                        Precio = m.Precio,
                        PrecioPromocion = m.PrecioPromocion??0,
                        PromocionSiguiente = nombresPromociones.Length > 1? nombresPromociones[1] : nombresPromociones[0],
                        PromocionAnterior = nombresPromociones.Length > 1 ? nombresPromociones[nombresPromociones.Length-1] : nombresPromociones[0]
                    })
                    .First();
            }
            else
            {
                int index = Array.IndexOf(nombresPromociones, id);
                vm = context.Menu
                  .Where(m => m.PrecioPromocion != null && m.Nombre==id)
                  .Select(m => new PromocionesViewModel
                  {
                      Id = m.Id,
                      Nombre = m.Nombre,
                      Descripción = m.Descripción,
                      Precio = m.Precio,
                      PrecioPromocion = m.PrecioPromocion ?? 0,
                      PromocionSiguiente = index+1 < nombresPromociones.Length ? nombresPromociones[index + 1] : nombresPromociones[0],
                      PromocionAnterior = index-1 >= 0 ? nombresPromociones[index - 1] : nombresPromociones[nombresPromociones.Length - 1]
                  })
                  .First();
            }
            return View(vm);
        }
        public IActionResult Menu(string? id)
        {

            MenuViewModel vm = null!;
            if (id != null)
            {
                vm = context.Menu
                    .Where(x => x.Nombre == id)
                    .Select(x => new MenuViewModel
                    {
                       id =  x.Id,
                        NombreSeleccionado = x.Nombre,
                      Descripcion =  x.Descripción
                    })
                    .First();
            }
            else
            {
                vm = context.Clasificacion.Include(x => x.Menu).First().Menu
                    .Select(x => new MenuViewModel
                    {
                       id = x.Id,
                       NombreSeleccionado=  x.Nombre,
Descripcion = x.Descripción
                    })
                    .First();
            }
                vm.Clasificacion = context.Clasificacion.Include(x => x.Menu)
                    .Select(c => new ClasificacionViewModel
                    {
                        nombre = c.Nombre,
                        Hamburguesas = c.Menu.Select(m => new HamburguesaViewModel
                        {
                            nombre = m.Nombre,
                            precio = (decimal)(m.PrecioPromocion != null ? m.PrecioPromocion.Value : m.Precio)

                        })
                    });

           

                return View(vm);

        }

    }
}

