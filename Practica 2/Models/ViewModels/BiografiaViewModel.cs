using Practica_2.Models.Entities;

namespace Practica_2.Models.ViewModels
{
    public class BiografiaViewModel
    {
            public int Id { get; set; }

            public string Nombre { get; set; } = null!;

            public string FechaNacimiento { get; set; } = null!;

            public string FechaFallecimiento { get; set; }= null!;

            public string? CiudadNacimiento { get; set; }

            public string EstadoRepublica { get; set; } = null!;

            public string Ocupacion { get; set; } = null!;

            public string InicioGobierno { get; set; } = null!;

            public string TerminoGobierno { get; set; } = null!;

            public string IdPartidoPolitico { get; set; } = null!;

            public string PartidoPolitico { get; set; } = null!;

        public string Biografia { get; set; } = null!;

       
        }
    }

