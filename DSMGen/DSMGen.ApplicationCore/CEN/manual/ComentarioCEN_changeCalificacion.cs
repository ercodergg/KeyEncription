
using System;
using System.Text;
using System.Collections.Generic;
using DSMGen.ApplicationCore.Exceptions;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


/*PROTECTED REGION ID(usingDSMGen.ApplicationCore.CEN.DSM_Comentario_changeCalificacion) ENABLED START*/
//  references to other libraries
/*PROTECTED REGION END*/

namespace DSMGen.ApplicationCore.CEN.DSM
{
public partial class ComentarioCEN
{
public void ChangeCalificacion (int p_oid, int p_calificacion)
{
        /*PROTECTED REGION ID(DSMGen.ApplicationCore.CEN.DSM_Comentario_changeCalificacion) ENABLED START*/

        // Write here your custom code...

        ComentarioEN en = _IComentarioRepository.ReadOID (p_oid);

        en.Calificacion = p_calificacion;

        _IComentarioRepository.ModifyDefault (en);

        /*PROTECTED REGION END*/
}
}
}
