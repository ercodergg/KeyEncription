
using System;
// Definición clase PedidoEN
namespace DSMGen.ApplicationCore.EN.DSM
{
public partial class PedidoEN
{
/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo precio
 */
private float precio;



/**
 *	Atributo fechaCreacion
 */
private Nullable<DateTime> fechaCreacion;



/**
 *	Atributo direccionEntrega
 */
private string direccionEntrega;



/**
 *	Atributo estado
 */
private DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum estado;



/**
 *	Atributo lineadPedido
 */
private System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN> lineadPedido;



/**
 *	Atributo restaurante
 */
private DSMGen.ApplicationCore.EN.DSM.RestauranteEN restaurante;



/**
 *	Atributo usuario
 */
private DSMGen.ApplicationCore.EN.DSM.UsuarioEN usuario;



/**
 *	Atributo usuario_0
 */
private DSMGen.ApplicationCore.EN.DSM.UsuarioEN usuario_0;






public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual float Precio {
        get { return precio; } set { precio = value;  }
}



public virtual Nullable<DateTime> FechaCreacion {
        get { return fechaCreacion; } set { fechaCreacion = value;  }
}



public virtual string DireccionEntrega {
        get { return direccionEntrega; } set { direccionEntrega = value;  }
}



public virtual DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum Estado {
        get { return estado; } set { estado = value;  }
}



public virtual System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN> LineadPedido {
        get { return lineadPedido; } set { lineadPedido = value;  }
}



public virtual DSMGen.ApplicationCore.EN.DSM.RestauranteEN Restaurante {
        get { return restaurante; } set { restaurante = value;  }
}



public virtual DSMGen.ApplicationCore.EN.DSM.UsuarioEN Usuario {
        get { return usuario; } set { usuario = value;  }
}



public virtual DSMGen.ApplicationCore.EN.DSM.UsuarioEN Usuario_0 {
        get { return usuario_0; } set { usuario_0 = value;  }
}





public PedidoEN()
{
        lineadPedido = new System.Collections.Generic.List<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN>();
}



public PedidoEN(int id, float precio, Nullable<DateTime> fechaCreacion, string direccionEntrega, DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum estado, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN> lineadPedido, DSMGen.ApplicationCore.EN.DSM.RestauranteEN restaurante, DSMGen.ApplicationCore.EN.DSM.UsuarioEN usuario, DSMGen.ApplicationCore.EN.DSM.UsuarioEN usuario_0
                )
{
        this.init (Id, precio, fechaCreacion, direccionEntrega, estado, lineadPedido, restaurante, usuario, usuario_0);
}


public PedidoEN(PedidoEN pedido)
{
        this.init (pedido.Id, pedido.Precio, pedido.FechaCreacion, pedido.DireccionEntrega, pedido.Estado, pedido.LineadPedido, pedido.Restaurante, pedido.Usuario, pedido.Usuario_0);
}

private void init (int id
                   , float precio, Nullable<DateTime> fechaCreacion, string direccionEntrega, DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum estado, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN> lineadPedido, DSMGen.ApplicationCore.EN.DSM.RestauranteEN restaurante, DSMGen.ApplicationCore.EN.DSM.UsuarioEN usuario, DSMGen.ApplicationCore.EN.DSM.UsuarioEN usuario_0)
{
        this.Id = id;


        this.Precio = precio;

        this.FechaCreacion = fechaCreacion;

        this.DireccionEntrega = direccionEntrega;

        this.Estado = estado;

        this.LineadPedido = lineadPedido;

        this.Restaurante = restaurante;

        this.Usuario = usuario;

        this.Usuario_0 = usuario_0;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        PedidoEN t = obj as PedidoEN;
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
