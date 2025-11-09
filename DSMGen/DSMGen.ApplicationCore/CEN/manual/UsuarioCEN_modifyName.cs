
using System;
using System.Text;
using System.Collections.Generic;
using DSMGen.ApplicationCore.Exceptions;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


/*PROTECTED REGION ID(usingDSMGen.ApplicationCore.CEN.DSM_Usuario_modifyName) ENABLED START*/
//  references to other libraries
/*PROTECTED REGION END*/

namespace DSMGen.ApplicationCore.CEN.DSM
{
public partial class UsuarioCEN
{
public void ModifyName (int p_oid, string p_nombre)
{
        /*PROTECTED REGION ID(DSMGen.ApplicationCore.CEN.DSM_Usuario_modifyName) ENABLED START*/

        // Write here your custom code...

        // Nos guardamos la info del usuario que nos pasan por paramentro en la variable "en"
        UsuarioEN en = _IUsuarioRepository.ReadOID (p_oid);

        en.Nombre = p_nombre;

        //Actualizada la informacion de "en" con el nuevo nombre, modificamos el usuario de forma final
        _IUsuarioRepository.ModifyDefault (en);


        /*PROTECTED REGION END*/
}
}
}
