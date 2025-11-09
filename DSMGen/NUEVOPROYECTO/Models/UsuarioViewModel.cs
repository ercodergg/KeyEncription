using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using DSMGen.ApplicationCore.Enumerated.DSM;
using DSMGen.ApplicationCore.EN.DSM;

namespace NUEVOPROYECTO.Models
{
    public class UsuarioViewModel
    {
        [ScaffoldColumn(false)]
        public int Dni { get; set; } // Identificador único del usuario

        [Display(Prompt = "Nombre del usuario", Description = "Nombre completo del usuario", Name = "Nombre")]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; }

        [Display(Prompt = "Correo electrónico del usuario", Description = "Correo electrónico asociado al usuario", Name = "Correo Electrónico")]
        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido")]
        public string CorreoElectronico { get; set; }

        [Display(Prompt = "Teléfono del usuario", Description = "Número de teléfono del usuario", Name = "Teléfono")]
        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Range(100000000, 999999999, ErrorMessage = "El teléfono debe ser un número válido de 9 dígitos")]
        public int Telefono { get; set; }

        [Display(Prompt = "Dirección del usuario", Description = "Dirección completa del usuario", Name = "Dirección")]
        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(200, ErrorMessage = "La dirección no puede exceder los 200 caracteres")]
        public string Direccion { get; set; }

        [Display(Prompt = "Contraseña del usuario", Description = "Contraseña de acceso del usuario", Name = "Contraseña")]
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        [StringLength(50, ErrorMessage = "La contraseña no puede exceder los 50 caracteres")]
        public string Pass { get; set; }

        [Display(Prompt = "Foto del usuario", Description = "Foto de perfil del usuario", Name = "Foto")]
        public IFormFile Foto { get; set; } // Propiedad opcional para subir una foto de perfil
    }
}
