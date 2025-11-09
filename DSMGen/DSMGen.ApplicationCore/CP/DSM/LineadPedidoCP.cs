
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
public partial class LineadPedidoCP : GenericBasicCP
{
public LineadPedidoCP(GenericSessionCP currentSession)
        : base (currentSession)
{
}

public LineadPedidoCP(GenericSessionCP currentSession, GenericUnitOfWorkUtils unitUtils)
        : base (currentSession, unitUtils)
{
}
}
}
