
using System;
using System.Text;
using System.Collections.Generic;
using DSMGen.ApplicationCore.Exceptions;
using DSMGen.ApplicationCore.EN.DSM;
using DSMGen.ApplicationCore.IRepository.DSM;
using DSMGen.ApplicationCore.CEN.DSM;
using DSMGen.ApplicationCore.Utils;



namespace DSMGen.ApplicationCore.CP.DSM
{
public partial class RestauranteCP : GenericBasicCP
{
public RestauranteCP(GenericSessionCP currentSession)
        : base (currentSession)
{
}

public RestauranteCP(GenericSessionCP currentSession, GenericUnitOfWorkUtils unitUtils)
        : base (currentSession, unitUtils)
{
}
}
}
