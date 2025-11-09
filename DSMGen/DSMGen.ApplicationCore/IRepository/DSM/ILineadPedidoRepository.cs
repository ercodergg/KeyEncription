
using System;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.CP.DSM;

namespace DSMGen.ApplicationCore.IRepository.DSM
{
public partial interface ILineadPedidoRepository
{
void setSessionCP (GenericSessionCP session);

LineadPedidoEN ReadOIDDefault (int id
                               );

void ModifyDefault (LineadPedidoEN lineadPedido);

System.Collections.Generic.IList<LineadPedidoEN> ReadAllDefault (int first, int size);



int New_ (LineadPedidoEN lineadPedido);

void Modify (LineadPedidoEN lineadPedido);


void Destroy (int id
              );


LineadPedidoEN ReadOID (int id
                        );


System.Collections.Generic.IList<LineadPedidoEN> ReadAll (int first, int size);
}
}
