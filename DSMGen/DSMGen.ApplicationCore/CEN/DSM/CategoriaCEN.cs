

using System;
using System.Text;
using System.Collections.Generic;

using DSMGen.ApplicationCore.Exceptions;

using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


namespace DSMGen.ApplicationCore.CEN.DSM
{
/*
 *      Definition of the class CategoriaCEN
 *
 */
public partial class CategoriaCEN
{
private ICategoriaRepository _ICategoriaRepository;

public CategoriaCEN(ICategoriaRepository _ICategoriaRepository)
{
        this._ICategoriaRepository = _ICategoriaRepository;
}

public ICategoriaRepository get_ICategoriaRepository ()
{
        return this._ICategoriaRepository;
}

public int New_ (string p_nombre, string p_descripcion)
{
        CategoriaEN categoriaEN = null;
        int oid;

        //Initialized CategoriaEN
        categoriaEN = new CategoriaEN ();
        categoriaEN.Nombre = p_nombre;

        categoriaEN.Descripcion = p_descripcion;



        oid = _ICategoriaRepository.New_ (categoriaEN);
        return oid;
}

public void Modify (int p_Categoria_OID, string p_nombre, string p_descripcion)
{
        CategoriaEN categoriaEN = null;

        //Initialized CategoriaEN
        categoriaEN = new CategoriaEN ();
        categoriaEN.Id = p_Categoria_OID;
        categoriaEN.Nombre = p_nombre;
        categoriaEN.Descripcion = p_descripcion;
        //Call to CategoriaRepository

        _ICategoriaRepository.Modify (categoriaEN);
}

public void Destroy (int id
                     )
{
        _ICategoriaRepository.Destroy (id);
}

public CategoriaEN ReadOID (int id
                            )
{
        CategoriaEN categoriaEN = null;

        categoriaEN = _ICategoriaRepository.ReadOID (id);
        return categoriaEN;
}

public System.Collections.Generic.IList<CategoriaEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<CategoriaEN> list = null;

        list = _ICategoriaRepository.ReadAll (first, size);
        return list;
}
}
}
