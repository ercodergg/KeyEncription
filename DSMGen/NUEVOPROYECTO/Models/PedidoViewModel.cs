using System.ComponentModel.DataAnnotations;
using DSMGen.ApplicationCore.Enumerated.DSM;

namespace WebApplication1.Models
{
    public class PedidoViewModel
    {
        [ScaffoldColumn(false)]
        public int Id { get; set; }

        [Display(Prompt = "Precio total del pedido", Name = "Precio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser un valor positivo")]
        public float Precio { get; set; }

        [Display(Prompt = "Fecha de creación del pedido", Name = "Fecha de Creación")]
        public System.DateTime? FechaCreacion { get; set; }

        [Display(Prompt = "Dirección de entrega del pedido", Name = "Dirección de Entrega")]
        [Required(ErrorMessage = "La dirección de entrega es obligatoria")]
        [StringLength(200, ErrorMessage = "La dirección no puede exceder los 200 caracteres")]
        public string? DireccionEntrega { get; set; }

        [Display(Prompt = "Estado del pedido", Name = "Estado")]
        [Required(ErrorMessage = "El estado del pedido es obligatorio")]
        public EstadoPedidoEnum Estado { get; set; }

        [Display(Prompt = "ID del restaurante asociado", Name = "Restaurante")]
        public int? RestauranteId { get; set; }

        [Display(Prompt = "ID del usuario asociado", Name = "Usuario")]
        public int? UsuarioId { get; set; }
    }
}
