using System.Collections.Generic;
using WebApplication1.Models;

namespace NUEVOPROYECTO.Models
{
    public class FiltrarArticulosViewModel
    {
        public List<RestauranteViewModel> Restaurantes { get; set; }
        public List<ArticuloViewModel> Articulos { get; set; }
        public int? RestauranteSeleccionadoId { get; set; }
    }
}