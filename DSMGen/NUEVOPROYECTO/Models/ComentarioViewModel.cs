using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ComentarioViewModel
    {
        [ScaffoldColumn(false)]
        public int Id { get; set; }

        [Display(Prompt = "Escribe tu comentario", Description = "Comentario del usuario", Name = "Comentario")]
        [Required(ErrorMessage = "El comentario es obligatorio")]
        [StringLength(500, ErrorMessage = "El comentario no puede exceder los 500 caracteres")]
        public string? Comentario { get; set; }

        [Display(Prompt = "Calificación del artículo", Description = "Calificación del usuario", Name = "Calificación")]
        [Range(1, 5, ErrorMessage = "La calificación debe estar entre 1 y 5")]
        public int Calificacion { get; set; }

        [Display(Prompt = "Fecha del comentario", Description = "Fecha del comentario", Name = "Fecha de Comentario")]
        public System.DateTime? FechaComentario { get; set; }

        [Display(Prompt = "ID del usuario que hizo el comentario", Description = "Usuario del comentario", Name = "Usuario")]
        public int? UsuarioId { get; set; }
    }
}
