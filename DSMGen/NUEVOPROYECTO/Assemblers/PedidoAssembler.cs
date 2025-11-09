using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.Enumerated.DSM;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Assemblers
{
    public class PedidoAssembler
    {
        public PedidoViewModel ConvertirENToModel(PedidoEN en)
        {
            PedidoViewModel model = new()
            {
                Id = en.Id,
                Precio = en.Precio,
                FechaCreacion = en.FechaCreacion,
                DireccionEntrega = en.DireccionEntrega,
                Estado = (EstadoPedidoEnum)en.Estado,
                RestauranteId = en.Restaurante?.Id,
                UsuarioId = en.Usuario?.Dni
            };

            return model;
        }

        public IList<PedidoViewModel> ConvertirListENToViewModel(IList<PedidoEN> ens)
        {
            IList<PedidoViewModel> models = new List<PedidoViewModel>();
            foreach (PedidoEN en in ens)
            {
                models.Add(ConvertirENToModel(en));
            }
            return models;
        }
    }
}
