namespace Practica_4.Models.ViewModels
{
    public class PromocionesViewModel
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = null!;

        public string Descripción { get; set; } = null!;

        public double Precio { get; set; }

        public string PromocionAnterior { get; set; } = null!;
        public string PromocionSiguiente { get; set; } = null!;

        public double PrecioPromocion { get; set; }

    }
}
