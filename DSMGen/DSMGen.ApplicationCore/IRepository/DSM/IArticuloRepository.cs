
using System;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.CP.DSM;

namespace DSMGen.ApplicationCore.IRepository.DSM
{
public partial interface IArticuloRepository
{
void setSessionCP (GenericSessionCP session);

ArticuloEN ReadOIDDefault (int id
                           );

void ModifyDefault (ArticuloEN articulo);

System.Collections.Generic.IList<ArticuloEN> ReadAllDefault (int first, int size);



int New_ (ArticuloEN articulo);

void Modify (ArticuloEN articulo);


void Destroy (int id
              );


ArticuloEN ReadOID (int id
                    );


System.Collections.Generic.IList<ArticuloEN> ReadAll (int first, int size);


System.Collections.Generic.IList<DSMGen.ApplicationCore.EN.DSM.ArticuloEN> GetArticlesByRestaurant (int p_id);
}
}
