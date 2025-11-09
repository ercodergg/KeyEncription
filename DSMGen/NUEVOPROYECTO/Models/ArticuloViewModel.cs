using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using DSMGen.ApplicationCore.Enumerated.DSM;

namespace NUEVOPROYECTO.Models
{
    public class ArticuloViewModel
    {
        [ScaffoldColumn(false)]
        public int Id { get; set; }

        [Display(Prompt = "Escribe el nombre del artículo", Description = "Nombre del artículo", Name = "Nombre")]
        [Required]
        public string Nombre { get; set; }

        [Display(Prompt = "Escribe una descripción del artículo", Description = "Descripción del artículo", Name = "Descripción")]
        public string Descripcion { get; set; }

        [Display(Prompt = "Escribe el precio del artículo", Description = "Precio del artículo", Name = "PVP")]
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public float Pvp { get; set; }

        [Display(Prompt = "Selecciona una foto del artículo", Description = "Foto del artículo", Name = "Foto")]
        public IFormFile Foto { get; set; } // Nueva propiedad para subir la foto

        [Display(Prompt = "ID del restaurante asociado", Description = "Restaurante asociado", Name = "Restaurante")]
        public int? RestauranteId { get; set; }

        [Display(Prompt = "ID de la categoría asociada", Description = "Categoría asociada", Name = "Categoría")]
        public int? CategoriaId { get; set; }
    }
}
