
using System;
// Definición clase UsuarioEN
namespace DSMGen.ApplicationCore.EN.DSM
{
public partial class UsuarioEN
{
/**
 *	Atributo dni
 */
private int dni;



/**
 *	Atributo nombre
 */
private string nombre;



/**
 *	Atributo correoElectronico
 */
private string correoElectronico;



/**
 *	Atributo telefono
 */
private int telefono;



/**
 *	Atributo direccion
 */
private string direccion;



/**
 *	Atributo pass
 */
private String pass;



/**
 *	Atributo comentario
 */
private System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> comentario;



/**
 *	Atributo cesta
 */
private DSMGen.ApplicationCore.EN.DSM.PedidoEN cesta;



/**
 *	Atributo historial
 */
private System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> historial;






public virtual int Dni {
        get { return dni; } set { dni = value;  }
}



public virtual string Nombre {
        get { return nombre; } set { nombre = value;  }
}



public virtual string CorreoElectronico {
        get { return correoElectronico; } set { correoElectronico = value;  }
}



public virtual int Telefono {
        get { return telefono; } set { telefono = value;  }
}



public virtual string Direccion {
        get { return direccion; } set { direccion = value;  }
}



public virtual String Pass {
        get { return pass; } set { pass = value;  }
}



public virtual System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> Comentario {
        get { return comentario; } set { comentario = value;  }
}



public virtual DSMGen.ApplicationCore.EN.DSM.PedidoEN Cesta {
        get { return cesta; } set { cesta = value;  }
}



public virtual System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> Historial {
        get { return historial; } set { historial = value;  }
}





public UsuarioEN()
{
        comentario = new System.Collections.Generic.List<DSMGen.ApplicationCore.EN.DSM.ComentarioEN>();
        historial = new System.Collections.Generic.List<DSMGen.ApplicationCore.EN.DSM.PedidoEN>();
}



public UsuarioEN(int dni, string nombre, string correoElectronico, int telefono, string direccion, String pass, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> comentario, DSMGen.ApplicationCore.EN.DSM.PedidoEN cesta, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> historial
                 )
{
        this.init (Dni, nombre, correoElectronico, telefono, direccion, pass, comentario, cesta, historial);
}


public UsuarioEN(UsuarioEN usuario)
{
        this.init (usuario.Dni, usuario.Nombre, usuario.CorreoElectronico, usuario.Telefono, usuario.Direccion, usuario.Pass, usuario.Comentario, usuario.Cesta, usuario.Historial);
}

private void init (int dni
                   , string nombre, string correoElectronico, int telefono, string direccion, String pass, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> comentario, DSMGen.ApplicationCore.EN.DSM.PedidoEN cesta, System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> historial)
{
        this.Dni = dni;


        this.Nombre = nombre;

        this.CorreoElectronico = correoElectronico;

        this.Telefono = telefono;

        this.Direccion = direccion;

        this.Pass = pass;

        this.Comentario = comentario;

        this.Cesta = cesta;

        this.Historial = historial;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        UsuarioEN t = obj as UsuarioEN;
        if (t == null)
                return false;
        if (Dni.Equals (t.Dni))
                return true;
        else
                return false;
}

public override int GetHashCode ()
{
        int hash = 13;

        hash += this.Dni.GetHashCode ();
        return hash;
}
}
}
