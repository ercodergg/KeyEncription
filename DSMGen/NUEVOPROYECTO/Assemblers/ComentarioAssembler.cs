using DSMGen.ApplicationCore.EN.DSM;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Assemblers
{
    public class ComentarioAssembler
    {
        public ComentarioViewModel ConvertirENToModel(ComentarioEN en)
        {
            ComentarioViewModel model = new()
            {
                Id = en.Id,
                Comentario = en.Comentario,
                Calificacion = en.Calificacion,
                FechaComentario = en.FechaComentario,
                UsuarioId = en.Usuario?.Dni
            };

            return model;
        }

        public IList<ComentarioViewModel> ConvertirListENToViewModel(IList<ComentarioEN> ens)
        {
            IList<ComentarioViewModel> models = new List<ComentarioViewModel>();
            foreach (ComentarioEN en in ens)
            {
                models.Add(ConvertirENToModel(en));
            }
            return models;
        }
    }
}
