
using System;
using System.Text;
using System.Collections.Generic;
using DSMGen.ApplicationCore.Exceptions;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


/*PROTECTED REGION ID(usingDSMGen.ApplicationCore.CEN.DSM_Articulo_changeDescripcion) ENABLED START*/
//  references to other libraries
/*PROTECTED REGION END*/

namespace DSMGen.ApplicationCore.CEN.DSM
{
public partial class ArticuloCEN
{
public void ChangeDescripcion (int p_oid, string p_descripcion)
{
        /*PROTECTED REGION ID(DSMGen.ApplicationCore.CEN.DSM_Articulo_changeDescripcion) ENABLED START*/

        // Write here your custom code...

        ArticuloEN en = _IArticuloRepository.ReadOID (p_oid);

        en.Descripcion = p_descripcion;

        _IArticuloRepository.ModifyDefault (en);

        /*PROTECTED REGION END*/
}
}
}
