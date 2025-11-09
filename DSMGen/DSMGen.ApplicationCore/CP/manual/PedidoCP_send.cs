
using System;
using System.Text;

using System.Collections.Generic;
using DSMGen.ApplicationCore.Exceptions;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;
using DSMGen.ApplicationCore.CEN.DSM;



/*PROTECTED REGION ID(usingDSMGen.ApplicationCore.CP.DSM_Pedido_send) ENABLED START*/
//  references to other libraries
/*PROTECTED REGION END*/

namespace DSMGen.ApplicationCore.CP.DSM
{
public partial class PedidoCP : GenericBasicCP
{
public void Send (int p_oid)
{
        /*PROTECTED REGION ID(DSMGen.ApplicationCore.CP.DSM_Pedido_send) ENABLED START*/

        PedidoCEN pedidoCEN = null;



        try
        {
                CPSession.SessionInitializeTransaction ();
                pedidoCEN = new  PedidoCEN (CPSession.UnitRepo.PedidoRepository);



                // Write here your custom transaction ...

                throw new NotImplementedException ("Method Send() not yet implemented.");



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
