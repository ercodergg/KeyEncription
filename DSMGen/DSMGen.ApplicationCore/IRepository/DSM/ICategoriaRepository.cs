
using System;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.CP.DSM;

namespace DSMGen.ApplicationCore.IRepository.DSM
{
public partial interface ICategoriaRepository
{
void setSessionCP (GenericSessionCP session);

CategoriaEN ReadOIDDefault (int id
                            );

void ModifyDefault (CategoriaEN categoria);

System.Collections.Generic.IList<CategoriaEN> ReadAllDefault (int first, int size);



int New_ (CategoriaEN categoria);

void Modify (CategoriaEN categoria);


void Destroy (int id
              );


CategoriaEN ReadOID (int id
                     );


System.Collections.Generic.IList<CategoriaEN> ReadAll (int first, int size);
}
}
