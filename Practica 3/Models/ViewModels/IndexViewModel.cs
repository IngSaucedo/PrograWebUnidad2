namespace Practica_3.Models.ViewModels
{
    public class IndexViewModel
    {
		public IEnumerable<CarreraModel>  Carreras { get; set; } = null!;

        public class CarreraModel
        {
            public string Plan { get; set; } = null!;
            public string Nombre { get; set; } = null!;
        }

    }
}
