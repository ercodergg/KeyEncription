using System;
using DSMGen.ApplicationCore.Enumerated.DSM;

namespace NUEVOPROYECTO.Models
{
    public class ErrorViewModel
    {
        public string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
