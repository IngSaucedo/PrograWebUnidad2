namespace Practica_3.Models.ViewModels
{
    public class InformacionViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Plan { get; set; } = null!;
        public string Especialidad { get; set; } = null!;
        public string? Descripcion { get; set; }

    }
}
