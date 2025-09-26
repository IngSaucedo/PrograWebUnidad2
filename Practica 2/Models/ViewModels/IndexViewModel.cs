namespace Practica_2.Models.ViewModels
{
    public class IndexViewModel
    {
        public List<PresidenteViewModel> Presidentes { get; set; } = new();
    }   

    public class PresidenteViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string PeriodoGobierno { get; set; } = null!;
    }
}
