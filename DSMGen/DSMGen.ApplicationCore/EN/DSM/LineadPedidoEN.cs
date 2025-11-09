
using System;
// Definición clase LineadPedidoEN
namespace DSMGen.ApplicationCore.EN.DSM
{
public partial class LineadPedidoEN
{
/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo cantidad
 */
private int cantidad;



/**
 *	Atributo elemento
 */
private string elemento;



/**
 *	Atributo importe
 */
private int importe;



/**
 *	Atributo articulo
 */
private DSMGen.ApplicationCore.EN.DSM.ArticuloEN articulo;



/**
 *	Atributo pedido
 */
private DSMGen.ApplicationCore.EN.DSM.PedidoEN pedido;






public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual int Cantidad {
        get { return cantidad; } set { cantidad = value;  }
}



public virtual string Elemento {
        get { return elemento; } set { elemento = value;  }
}



public virtual int Importe {
        get { return importe; } set { importe = value;  }
}



public virtual DSMGen.ApplicationCore.EN.DSM.ArticuloEN Articulo {
        get { return articulo; } set { articulo = value;  }
}



public virtual DSMGen.ApplicationCore.EN.DSM.PedidoEN Pedido {
        get { return pedido; } set { pedido = value;  }
}





public LineadPedidoEN()
{
}



public LineadPedidoEN(int id, int cantidad, string elemento, int importe, DSMGen.ApplicationCore.EN.DSM.ArticuloEN articulo, DSMGen.ApplicationCore.EN.DSM.PedidoEN pedido
                      )
{
        this.init (Id, cantidad, elemento, importe, articulo, pedido);
}


public LineadPedidoEN(LineadPedidoEN lineadPedido)
{
        this.init (lineadPedido.Id, lineadPedido.Cantidad, lineadPedido.Elemento, lineadPedido.Importe, lineadPedido.Articulo, lineadPedido.Pedido);
}

private void init (int id
                   , int cantidad, string elemento, int importe, DSMGen.ApplicationCore.EN.DSM.ArticuloEN articulo, DSMGen.ApplicationCore.EN.DSM.PedidoEN pedido)
{
        this.Id = id;


        this.Cantidad = cantidad;

        this.Elemento = elemento;

        this.Importe = importe;

        this.Articulo = articulo;

        this.Pedido = pedido;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        LineadPedidoEN t = obj as LineadPedidoEN;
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
