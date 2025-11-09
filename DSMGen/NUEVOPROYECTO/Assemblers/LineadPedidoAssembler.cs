using DSMGen.ApplicationCore.EN.DSM;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Assemblers
{
    public class LineadPedidoAssembler
    {
        public LineadPedidoViewModel ConvertirENToModel(LineadPedidoEN en)
        {
            LineadPedidoViewModel model = new()
            {
                Id = en.Id,
                Cantidad = en.Cantidad,
                Elemento = en.Elemento,
                Importe = en.Importe,
                ArticuloId = en.Articulo?.Id,
                PedidoId = en.Pedido?.Id
            };

            return model;
        }

        public IList<LineadPedidoViewModel> ConvertirListENToViewModel(IList<LineadPedidoEN> ens)
        {
            IList<LineadPedidoViewModel> models = new List<LineadPedidoViewModel>();
            foreach (LineadPedidoEN en in ens)
            {
                models.Add(ConvertirENToModel(en));
            }
            return models;
        }
    }
}
