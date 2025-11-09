using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class RestauranteViewModel
    {
        [ScaffoldColumn(false)]
        public int Id { get; set; }

        [Display(Prompt = "Nombre del restaurante", Name = "Nombre")]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string? Nombre { get; set; }

        [Display(Prompt = "Dirección del restaurante", Name = "Dirección")]
        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(200, ErrorMessage = "La dirección no puede exceder los 200 caracteres")]
        public string? Direccion { get; set; }

        [Display(Prompt = "Tipo de cocina del restaurante", Name = "Tipo de Cocina")]
        [Required(ErrorMessage = "El tipo de cocina es obligatorio")]
        [StringLength(50, ErrorMessage = "El tipo de cocina no puede exceder los 50 caracteres")]
        public string? TipoCocina { get; set; }

        [Display(Prompt = "Correo electrónico del restaurante", Name = "Correo Electrónico")]
        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido")]
        public string? CorreoElectronico { get; set; }

        [Display(Prompt = "Teléfono del restaurante", Name = "Teléfono")]
        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Range(100000000, 999999999, ErrorMessage = "El teléfono debe ser un número válido de 9 dígitos")]
        public int Telefono { get; set; }
    }
}
