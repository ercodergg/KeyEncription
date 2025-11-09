
using System;
// Definición clase ArticuloEN
namespace DSMGen.ApplicationCore.EN.DSM
{
public partial class ArticuloEN
{

private int id;
private string nombre;
private string descripcion;
private float pvp;
private string foto;

private System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> comentario;
private DSMGen.ApplicationCore.EN.DSM.RestauranteEN restaurante;
private DSMGen.ApplicationCore.EN.DSM.CategoriaEN categoria;
private System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN> lineadPedido;

public virtual int Id {
        get { return id; } set { id = value;  }
}

public virtual string Nombre {
        get { return nombre; } set { nombre = value;  }
}

public virtual string Descripcion {
        get { return descripcion; } set { descripcion = value;  }
}

public virtual float Pvp {
        get { return pvp; } set { pvp = value;  }
}
public virtual string Foto {
        get { return foto; } set { foto = value;  }
}
        public virtual System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> Comentario {
        get { return comentario; } set { comentario = value;  }
}

public virtual DSMGen.ApplicationCore.EN.DSM.RestauranteEN Restaurante {
        get { return restaurante; } set { restaurante = value;  }
}

public virtual DSMGen.ApplicationCore.EN.DSM.CategoriaEN Categoria {
        get { return categoria; } set { categoria = value;  }
}

public virtual System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN> LineadPedido {
        get { return lineadPedido; } set { lineadPedido = value;  }
}

public ArticuloEN()
{
        comentario = new System.Collections.Generic.List<DSMGen.ApplicationCore.EN.DSM.ComentarioEN>();
        lineadPedido = new System.Collections.Generic.List<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN>();
}

        // Constructor modificado
        public ArticuloEN(int id, string nombre, string descripcion, float pvp, string foto,
                          System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> comentario,
                          DSMGen.ApplicationCore.EN.DSM.RestauranteEN restaurante,
                          DSMGen.ApplicationCore.EN.DSM.CategoriaEN categoria,
                          System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN> lineadPedido)
        {
            this.init(id, nombre, descripcion, pvp, foto, comentario, restaurante, categoria, lineadPedido);
        }

        public ArticuloEN(ArticuloEN articulo)
        {
            // Corrección: usar articulo.Id, articulo.Nombre, etc.
            this.init(articulo.Id, articulo.Nombre, articulo.Descripcion, articulo.Pvp, articulo.Foto,
                       articulo.Comentario, articulo.Restaurante, articulo.Categoria, articulo.LineadPedido);
        }

        private void init(int id, string nombre, string descripcion, float pvp, string foto,
                           System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> comentario,
                           DSMGen.ApplicationCore.EN.DSM.RestauranteEN restaurante,
                           DSMGen.ApplicationCore.EN.DSM.CategoriaEN categoria,
                           System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.LineadPedidoEN> lineadPedido)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Descripcion = descripcion;
            this.Pvp = pvp;
            this.Foto = foto;
            this.Comentario = comentario;
            this.Restaurante = restaurante;
            this.Categoria = categoria;
            this.LineadPedido = lineadPedido;
        }
    


public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        ArticuloEN t = obj as ArticuloEN;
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
