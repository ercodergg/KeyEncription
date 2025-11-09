using System.ComponentModel.DataAnnotations;
using DSMGen.ApplicationCore.Enumerated.DSM;

namespace WebApplication1.Models
{
    public class CategoriaViewModel
    {
        [ScaffoldColumn(false)]
        public int Id { get; set; }

        [Display(Prompt = "Escribe el nombre de la categoría", Description = "Nombre de la categoría", Name = "Nombre")]
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        public string? Nombre { get; set; }

        [Display(Prompt = "Escribe una descripción para la categoría", Description = "Descripción de la categoría", Name = "Descripción")]
        public string? Descripcion { get; set; }
    }
}
