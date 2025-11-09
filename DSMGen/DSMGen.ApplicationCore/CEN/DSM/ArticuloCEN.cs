

using System;
using System.Text;
using System.Collections.Generic;

using DSMGen.ApplicationCore.Exceptions;

using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


namespace DSMGen.ApplicationCore.CEN.DSM
{
/*
 *      Definition of the class ArticuloCEN
 *
 */
public partial class ArticuloCEN
{
private IArticuloRepository _IArticuloRepository;

public ArticuloCEN(IArticuloRepository _IArticuloRepository)
{
        this._IArticuloRepository = _IArticuloRepository;
}

public IArticuloRepository get_IArticuloRepository ()
{
        return this._IArticuloRepository;
}

        public int New_(string p_nombre, string p_descripcion, float p_pvp, string p_foto, int p_restaurante, int p_categoria)
        {
            ArticuloEN articuloEN = new ArticuloEN();
            int oid;

            articuloEN.Nombre = p_nombre;
            articuloEN.Descripcion = p_descripcion;
            articuloEN.Pvp = p_pvp;
            articuloEN.Foto = p_foto; // Asignar la ruta de la foto

            if (p_restaurante != -1)
            {
                articuloEN.Restaurante = new RestauranteEN();
                articuloEN.Restaurante.Id = p_restaurante;
            }

            if (p_categoria != -1)
            {
                articuloEN.Categoria = new CategoriaEN();
                articuloEN.Categoria.Id = p_categoria;
            }

            oid = _IArticuloRepository.New_(articuloEN);
            return oid;
        }


        public void Modify (int p_Articulo_OID, string p_nombre, string p_descripcion, float p_pvp)
{
        ArticuloEN articuloEN = null;

        //Initialized ArticuloEN
        articuloEN = new ArticuloEN ();
        articuloEN.Id = p_Articulo_OID;
        articuloEN.Nombre = p_nombre;
        articuloEN.Descripcion = p_descripcion;
        articuloEN.Pvp = p_pvp;
        //Call to ArticuloRepository

        _IArticuloRepository.Modify (articuloEN);
}

public void Destroy (int id
                     )
{
        _IArticuloRepository.Destroy (id);
}

public ArticuloEN ReadOID (int id
                           )
{
        ArticuloEN articuloEN = null;

        articuloEN = _IArticuloRepository.ReadOID (id);
        return articuloEN;
}

public System.Collections.Generic.IList<ArticuloEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<ArticuloEN> list = null;

        list = _IArticuloRepository.ReadAll (first, size);
        return list;
}
public System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> GetArticlesByRestaurant (int p_id)
{
        return _IArticuloRepository.GetArticlesByRestaurant (p_id);
}
}
}
