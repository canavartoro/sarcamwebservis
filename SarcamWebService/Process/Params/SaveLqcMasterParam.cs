using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Process.Params
{
    public class SaveLqcMasterParam : ServiceParam
    {
        public int Result { get; set; }
        public int ResultType { get; set; }
        public MasterQM Master { get; set; }
        public List<MasterQD> Details { get; set; }
        public List<string> Files { get; set; }
    }
}