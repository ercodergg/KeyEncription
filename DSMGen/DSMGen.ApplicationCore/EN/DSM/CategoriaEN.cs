
using System;
// Definición clase CategoriaEN
namespace DSMGen.ApplicationCore.EN.DSM
{
public partial class CategoriaEN
{
/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo nombre
 */
private string nombre;



/**
 *	Atributo descripcion
 */
private string descripcion;



/**
 *	Atributo articulo
 */
private System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> articulo;






public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual string Nombre {
        get { return nombre; } set { nombre = value;  }
}



public virtual string Descripcion {
        get { return descripcion; } set { descripcion = value;  }
}



public virtual System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> Articulo {
        get { return articulo; } set { articulo = value;  }
}





public CategoriaEN()
{
        articulo = new System.Collections.Generic.List<DSMGen.ApplicationCore.EN.DSM.ArticuloEN>();
}



public CategoriaEN(int id, string nombre, string descripcion, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> articulo
                   )
{
        this.init (Id, nombre, descripcion, articulo);
}


public CategoriaEN(CategoriaEN categoria)
{
        this.init (categoria.Id, categoria.Nombre, categoria.Descripcion, categoria.Articulo);
}

private void init (int id
                   , string nombre, string descripcion, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> articulo)
{
        this.Id = id;


        this.Nombre = nombre;

        this.Descripcion = descripcion;

        this.Articulo = articulo;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        CategoriaEN t = obj as CategoriaEN;
        if (t == null)
                return false;
        if (Id.Equals (t.Id))
                return true;
        else
                return false;
}

public override int GetHashCode ()
{
        int hash = 13;

        hash += this.Id.GetHashCode ();
        return hash;
}
}
}
