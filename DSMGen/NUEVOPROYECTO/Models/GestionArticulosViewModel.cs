using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using DSMGen.ApplicationCore.Enumerated.DSM;
using System.Collections.Generic;



namespace NUEVOPROYECTO.Models
{
    public class GestionArticulosViewModel
    {
        public int RestauranteId { get; set; }
        public string RestauranteNombre { get; set; }
        public IEnumerable<ArticuloViewModel> Articulos { get; set; }
    }

}