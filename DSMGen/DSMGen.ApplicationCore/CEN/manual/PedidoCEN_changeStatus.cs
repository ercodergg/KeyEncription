
using System;
using System.Text;
using System.Collections.Generic;
using DSMGen.ApplicationCore.Exceptions;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;


/*PROTECTED REGION ID(usingDSMGen.ApplicationCore.CEN.DSM_Pedido_changeStatus) ENABLED START*/
//  references to other libraries
/*PROTECTED REGION END*/

namespace DSMGen.ApplicationCore.CEN.DSM
{
public partial class PedidoCEN
{
public void ChangeStatus (int p_oid, int p_status)
{
        /*PROTECTED REGION ID(DSMGen.ApplicationCore.CEN.DSM_Pedido_changeStatus) ENABLED START*/

        // Write here your custom code...

        PedidoEN en = _IPedidoRepository.ReadOID (p_oid);

        //Comprobamos que accion hacer
        if (p_status == 1) {
                en.Estado = DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum.cesta;
        }
        else if (p_status == 2) {
                en.Estado = DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum.pagado;
        }
        else if (p_status == 3) {
                en.Estado = DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum.encamino;
        }
        else{
                en.Estado = DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum.rechazado;
        }

        //Actualizada la informacion de "en" con el nuevo estado, modificamos el pedido de forma final
        _IPedidoRepository.ModifyDefault (en);

        /*PROTECTED REGION END*/
}

        public void Modify(int id, float precio, DateTime? fechaCreacion, string direccionEntrega)
        {
            throw new NotImplementedException();
        }
    }
}
