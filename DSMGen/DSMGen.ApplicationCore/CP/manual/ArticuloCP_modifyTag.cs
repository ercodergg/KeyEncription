
using System;
using System.Text;

using System.Collections.Generic;
using DSMGen.ApplicationCore.Exceptions;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;
using DSMGen.ApplicationCore.CEN.DSM;



/*PROTECTED REGION ID(usingDSMGen.ApplicationCore.CP.DSM_Articulo_modifyTag) ENABLED START*/
//  references to other libraries
/*PROTECTED REGION END*/

namespace DSMGen.ApplicationCore.CP.DSM
{
public partial class ArticuloCP : GenericBasicCP
{
public void ModifyTag (int p_oid, int p_tag)
{
        /*PROTECTED REGION ID(DSMGen.ApplicationCore.CP.DSM_Articulo_modifyTag) ENABLED START*/

        ArticuloCEN articuloCEN = null;



        try
        {
                CPSession.SessionInitializeTransaction ();
                articuloCEN = new  ArticuloCEN (CPSession.UnitRepo.ArticuloRepository);



                // Write here your custom transaction ...

                throw new NotImplementedException ("Method ModifyTag() not yet implemented.");



                CPSession.Commit ();
        }
        catch (Exception ex)
        {
                CPSession.RollBack ();
                throw ex;
        }
        finally
        {
                CPSession.SessionClose ();
        }


        /*PROTECTED REGION END*/
}
}
}
