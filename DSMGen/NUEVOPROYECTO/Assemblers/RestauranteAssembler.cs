using DSMGen.ApplicationCore.EN.DSM;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Assemblers
{
    public class RestauranteAssembler
    {
        public RestauranteViewModel ConvertirENToModel(RestauranteEN en)
        {
            RestauranteViewModel model = new()
            {
                Id = en.Id,
                Nombre = en.Nombre,
                Direccion = en.Direccion,
                TipoCocina = en.TipoCocina,
                CorreoElectronico = en.CorreoElectronico,
                Telefono = en.Telefono
            };

            return model;
        }

        public IList<RestauranteViewModel> ConvertirListENToViewModel(IList<RestauranteEN> ens)
        {
            IList<RestauranteViewModel> models = new List<RestauranteViewModel>();
            foreach (RestauranteEN en in ens)
            {
                models.Add(ConvertirENToModel(en));
            }
            return models;
        }
    }
}
