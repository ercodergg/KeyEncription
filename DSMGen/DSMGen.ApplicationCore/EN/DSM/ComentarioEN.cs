
using System;
// Definición clase ComentarioEN
namespace DSMGen.ApplicationCore.EN.DSM
{
public partial class ComentarioEN
{
/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo comentario
 */
private string comentario;



/**
 *	Atributo calificacion
 */
private int calificacion;



/**
 *	Atributo fechaComentario
 */
private Nullable<DateTime> fechaComentario;



/**
 *	Atributo articulo
 */
private DSMGen.ApplicationCore.EN.DSM.ArticuloEN articulo;



/**
 *	Atributo restaurante
 */
private DSMGen.ApplicationCore.EN.DSM.RestauranteEN restaurante;



/**
 *	Atributo usuario
 */
private DSMGen.ApplicationCore.EN.DSM.UsuarioEN usuario;






public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual string Comentario {
        get { return comentario; } set { comentario = value;  }
}



public virtual int Calificacion {
        get { return calificacion; } set { calificacion = value;  }
}



public virtual Nullable<DateTime> FechaComentario {
        get { return fechaComentario; } set { fechaComentario = value;  }
}



public virtual DSMGen.ApplicationCore.EN.DSM.ArticuloEN Articulo {
        get { return articulo; } set { articulo = value;  }
}



public virtual DSMGen.ApplicationCore.EN.DSM.RestauranteEN Restaurante {
        get { return restaurante; } set { restaurante = value;  }
}



public virtual DSMGen.ApplicationCore.EN.DSM.UsuarioEN Usuario {
        get { return usuario; } set { usuario = value;  }
}





public ComentarioEN()
{
}



public ComentarioEN(int id, string comentario, int calificacion, Nullable<DateTime> fechaComentario, DSMGen.ApplicationCore.EN.DSM.ArticuloEN articulo, DSMGen.ApplicationCore.EN.DSM.RestauranteEN restaurante, DSMGen.ApplicationCore.EN.DSM.UsuarioEN usuario
                    )
{
        this.init (Id, comentario, calificacion, fechaComentario, articulo, restaurante, usuario);
}


public ComentarioEN(ComentarioEN comentario)
{
        this.init (comentario.Id, comentario.Comentario, comentario.Calificacion, comentario.FechaComentario, comentario.Articulo, comentario.Restaurante, comentario.Usuario);
}

private void init (int id
                   , string comentario, int calificacion, Nullable<DateTime> fechaComentario, DSMGen.ApplicationCore.EN.DSM.ArticuloEN articulo, DSMGen.ApplicationCore.EN.DSM.RestauranteEN restaurante, DSMGen.ApplicationCore.EN.DSM.UsuarioEN usuario)
{
        this.Id = id;


        this.Comentario = comentario;

        this.Calificacion = calificacion;

        this.FechaComentario = fechaComentario;

        this.Articulo = articulo;

        this.Restaurante = restaurante;

        this.Usuario = usuario;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        ComentarioEN t = obj as ComentarioEN;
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
