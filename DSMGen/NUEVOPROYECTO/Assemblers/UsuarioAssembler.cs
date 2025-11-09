using DSMGen.ApplicationCore.EN.DSM;
using NUEVOPROYECTO.Models;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Assemblers
{
    public class UsuarioAssembler
    {
        /// <summary>
        /// Convierte un objeto UsuarioEN en UsuarioViewModel.
        /// </summary>
        /// <param name="en">Instancia de UsuarioEN.</param>
        /// <returns>Instancia de UsuarioViewModel.</returns>
        public UsuarioViewModel ConvertirENToModel(UsuarioEN en)
        {
            if (en == null)
                return null;

            UsuarioViewModel model = new()
            {
                Dni = en.Dni,
                Nombre = en.Nombre,
                CorreoElectronico = en.CorreoElectronico,
                Telefono = en.Telefono,
                Direccion = en.Direccion
            };

            return model;
        }

        /// <summary>
        /// Convierte una lista de UsuarioEN en una lista de UsuarioViewModel.
        /// </summary>
        /// <param name="ens">Lista de UsuarioEN.</param>
        /// <returns>Lista de UsuarioViewModel.</returns>
        public IList<UsuarioViewModel> ConvertirListENToViewModel(IList<UsuarioEN> ens)
        {
            if (ens == null || ens.Count == 0)
                return new List<UsuarioViewModel>();

            IList<UsuarioViewModel> models = new List<UsuarioViewModel>();
            foreach (UsuarioEN en in ens)
            {
                models.Add(ConvertirENToModel(en));
            }
            return models;
        }
    }
}
