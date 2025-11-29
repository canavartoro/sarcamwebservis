using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Process.Objects
{
    public class TransportTypesInf
    {
        public List<UTerminalService.NameIdItem> TransportTypes { get; set; }
        public List<UTerminalService.NameIdItem> Transporters { get; set; }
    }
}