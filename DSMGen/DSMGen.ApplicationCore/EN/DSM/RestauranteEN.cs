
using System;
// Definición clase RestauranteEN
namespace DSMGen.ApplicationCore.EN.DSM
{
public partial class RestauranteEN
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
 *	Atributo direccion
 */
private string direccion;



/**
 *	Atributo tipoCocina
 */
private string tipoCocina;



/**
 *	Atributo correoElectronico
 */
private string correoElectronico;



/**
 *	Atributo telefono
 */
private int telefono;



/**
 *	Atributo comentario
 */
private System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> comentario;



/**
 *	Atributo articulo
 */
private System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> articulo;



/**
 *	Atributo pedido
 */
private System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> pedido;






public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual string Nombre {
        get { return nombre; } set { nombre = value;  }
}



public virtual string Direccion {
        get { return direccion; } set { direccion = value;  }
}



public virtual string TipoCocina {
        get { return tipoCocina; } set { tipoCocina = value;  }
}



public virtual string CorreoElectronico {
        get { return correoElectronico; } set { correoElectronico = value;  }
}



public virtual int Telefono {
        get { return telefono; } set { telefono = value;  }
}



public virtual System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> Comentario {
        get { return comentario; } set { comentario = value;  }
}



public virtual System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> Articulo {
        get { return articulo; } set { articulo = value;  }
}



public virtual System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> Pedido {
        get { return pedido; } set { pedido = value;  }
}





public RestauranteEN()
{
        comentario = new System.Collections.Generic.List<DSMGen.ApplicationCore.EN.DSM.ComentarioEN>();
        articulo = new System.Collections.Generic.List<DSMGen.ApplicationCore.EN.DSM.ArticuloEN>();
        pedido = new System.Collections.Generic.List<DSMGen.ApplicationCore.EN.DSM.PedidoEN>();
}



public RestauranteEN(int id, string nombre, string direccion, string tipoCocina, string correoElectronico, int telefono, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> comentario, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> articulo, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> pedido
                     )
{
        this.init (Id, nombre, direccion, tipoCocina, correoElectronico, telefono, comentario, articulo, pedido);
}


public RestauranteEN(RestauranteEN restaurante)
{
        this.init (restaurante.Id, restaurante.Nombre, restaurante.Direccion, restaurante.TipoCocina, restaurante.CorreoElectronico, restaurante.Telefono, restaurante.Comentario, restaurante.Articulo, restaurante.Pedido);
}

private void init (int id
                   , string nombre, string direccion, string tipoCocina, string correoElectronico, int telefono, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> comentario, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> articulo, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> pedido)
{
        this.Id = id;


        this.Nombre = nombre;

        this.Direccion = direccion;

        this.TipoCocina = tipoCocina;

        this.CorreoElectronico = correoElectronico;

        this.Telefono = telefono;

        this.Comentario = comentario;

        this.Articulo = articulo;

        this.Pedido = pedido;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        RestauranteEN t = obj as RestauranteEN;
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
