
using System;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.CP.DSM;

namespace DSMGen.ApplicationCore.IRepository.DSM
{
public partial interface IPedidoRepository
{
void setSessionCP (GenericSessionCP session);

PedidoEN ReadOIDDefault (int id
                         );

void ModifyDefault (PedidoEN pedido);

System.Collections.Generic.IList<PedidoEN> ReadAllDefault (int first, int size);



int New_ (PedidoEN pedido);

void Modify (PedidoEN pedido);


void Destroy (int id
              );


PedidoEN ReadOID (int id
                  );


System.Collections.Generic.IList<PedidoEN> ReadAll (int first, int size);





System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> GetPedidosUsu (int p_dni);


System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.PedidoEN> GetEstadoPedido (DSMGen.ApplicationCore.Enumerated.DSM.EstadoPedidoEnum ? p_estado);
}
}
