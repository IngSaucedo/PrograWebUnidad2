namespace Practica_4.Models.ViewModels
{
    public class MenuViewModel
    {
        public int id { get; set; }
        public string NombreSeleccionado { get; set; } = null!;
        public string Descripcion { get; set; } = null!;

        public IEnumerable<ClasificacionViewModel> Clasificacion { get; set; } = null!;

    }
    public class HamburguesaViewModel
    {
        public string nombre { get; set; } = null!;
        public decimal precio { get; set; }

    }
    public class ClasificacionViewModel
    {
        public string nombre { get; set; } = null!;
        public IEnumerable<HamburguesaViewModel> Hamburguesas { get; set; } = null!;
    }
}
