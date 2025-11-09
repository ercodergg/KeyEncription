using DSMGen.ApplicationCore.EN.DSM;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Assemblers
{
    public class CategoriaAssembler
    {
        public CategoriaViewModel ConvertirENToModel(CategoriaEN en)
        {
            CategoriaViewModel model = new()
            {
                Id = en.Id,
                Nombre = en.Nombre,
                Descripcion = en.Descripcion
            };

            return model;
        }

        public IList<CategoriaViewModel> ConvertirListENToViewModel(IList<CategoriaEN> ens)
        {
            IList<CategoriaViewModel> models = new List<CategoriaViewModel>();
            foreach (CategoriaEN en in ens)
            {
                models.Add(ConvertirENToModel(en));
            }
            return models;
        }
    }
}
