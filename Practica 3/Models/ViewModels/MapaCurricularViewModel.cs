namespace Practica_3.Models.ViewModels
{
    public class MapaCurricularViewModel
    {
        public string nombre { get; set; } = null!;
        public string plan { get; set; } = null!;
        public int creditosTotales { get; set; }
        public IEnumerable<SemestreModel> Semestre { get; set; } = null!;



    }
    public class SemestreModel
    {
        public string nombre { get; set; } = null!;
        public int numero { get; set; }
        public IEnumerable<MateriaModel> materias { get; set; } = null!;
    }
    public class MateriaModel
    {
        public string clave { get; set; } = null!;
        public string nombre { get; set; } = null!;
        public string TPC { get; set; } = null!;

    }
}
