

using System;
using System.Text;
using System.Collections.Generic;

using DSMGen.ApplicationCore.Exceptions;

using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


namespace DSMGen.ApplicationCore.CEN.DSM
{
/*
 *      Definition of the class ComentarioCEN
 *
 */
public partial class ComentarioCEN
{
private IComentarioRepository _IComentarioRepository;

public ComentarioCEN(IComentarioRepository _IComentarioRepository)
{
        this._IComentarioRepository = _IComentarioRepository;
}

public IComentarioRepository get_IComentarioRepository ()
{
        return this._IComentarioRepository;
}

public int New_ (string p_comentario, int p_calificacion, Nullable<DateTime> p_fechaComentario, int p_usuario)
{
        ComentarioEN comentarioEN = null;
        int oid;

        //Initialized ComentarioEN
        comentarioEN = new ComentarioEN ();
        comentarioEN.Comentario = p_comentario;

        comentarioEN.Calificacion = p_calificacion;

        comentarioEN.FechaComentario = p_fechaComentario;


        if (p_usuario != -1) {
                // El argumento p_usuario -> Property usuario es oid = false
                // Lista de oids id
                comentarioEN.Usuario = new DSMGen.ApplicationCore.EN.DSM.UsuarioEN ();
                comentarioEN.Usuario.Dni = p_usuario;
        }



        oid = _IComentarioRepository.New_ (comentarioEN);
        return oid;
}

public void Modify (int p_Comentario_OID, string p_comentario, int p_calificacion, Nullable<DateTime> p_fechaComentario)
{
        ComentarioEN comentarioEN = null;

        //Initialized ComentarioEN
        comentarioEN = new ComentarioEN ();
        comentarioEN.Id = p_Comentario_OID;
        comentarioEN.Comentario = p_comentario;
        comentarioEN.Calificacion = p_calificacion;
        comentarioEN.FechaComentario = p_fechaComentario;
        //Call to ComentarioRepository

        _IComentarioRepository.Modify (comentarioEN);
}

public void Destroy (int id
                     )
{
        _IComentarioRepository.Destroy (id);
}

public ComentarioEN ReadOID (int id
                             )
{
        ComentarioEN comentarioEN = null;

        comentarioEN = _IComentarioRepository.ReadOID (id);
        return comentarioEN;
}

public System.Collections.Generic.IList<ComentarioEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<ComentarioEN> list = null;

        list = _IComentarioRepository.ReadAll (first, size);
        return list;
}
public System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ComentarioEN> GetCommentsByArticle (int p_articulo)
{
        return _IComentarioRepository.GetCommentsByArticle (p_articulo);
}
}
}
