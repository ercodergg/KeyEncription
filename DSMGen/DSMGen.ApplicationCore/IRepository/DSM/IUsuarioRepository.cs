
using System;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.CP.DSM;

namespace DSMGen.ApplicationCore.IRepository.DSM
{
public partial interface IUsuarioRepository
{
void setSessionCP (GenericSessionCP session);

UsuarioEN ReadOIDDefault (int dni
                          );

void ModifyDefault (UsuarioEN usuario);

System.Collections.Generic.IList<UsuarioEN> ReadAllDefault (int first, int size);



int New_ (UsuarioEN usuario);

void Modify (UsuarioEN usuario);


void Destroy (int dni
              );


UsuarioEN ReadOID (int dni
                   );


System.Collections.Generic.IList<UsuarioEN> ReadAll (int first, int size);
}
}
