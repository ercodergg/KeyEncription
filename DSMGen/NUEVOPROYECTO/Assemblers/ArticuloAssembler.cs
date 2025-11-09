using DSMGen.ApplicationCore.EN.DSM;
using NUEVOPROYECTO.Models;
using System.Collections.Generic;

namespace WebApplication1.Assemblers
{
    public class ArticuloAssembler
    {
        public ArticuloViewModel ConvertirENToModel(ArticuloEN en)
        {
            ArticuloViewModel model = new()
            {
                Id = en.Id,
                Nombre = en.Nombre,
                Descripcion = en.Descripcion,
                Pvp = en.Pvp,
                RestauranteId = en.Restaurante?.Id,
                CategoriaId = en.Categoria?.Id
            };

            return model;
        }

        public IList<ArticuloViewModel> ConvertirListENToViewModel(IList<ArticuloEN> ens)
        {
            IList<ArticuloViewModel> models = new List<ArticuloViewModel>();
            foreach (ArticuloEN en in ens)
            {
                models.Add(ConvertirENToModel(en));
            }
            return models;
        }
    }
}
