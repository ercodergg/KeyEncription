using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class LineadPedidoViewModel
    {
        [ScaffoldColumn(false)]
        public int Id { get; set; }

        [Display(Prompt = "Cantidad de elementos en la línea de pedido", Name = "Cantidad")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser un número positivo")]
        public int Cantidad { get; set; }

        [Display(Prompt = "Descripción del elemento", Name = "Elemento")]
        [Required(ErrorMessage = "El elemento es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre del elemento no puede exceder los 100 caracteres")]
        public string? Elemento { get; set; }

        [Display(Prompt = "Importe total de la línea de pedido", Name = "Importe")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El importe debe ser un valor positivo")]
        public int Importe { get; set; }

        [Display(Prompt = "ID del artículo asociado", Name = "Artículo")]
        public int? ArticuloId { get; set; }

        [Display(Prompt = "ID del pedido asociado", Name = "Pedido")]
        public int? PedidoId { get; set; }
    }
}
