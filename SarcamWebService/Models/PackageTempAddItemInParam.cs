using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Models
{
    public class PackageTempAddItemInParam
    {
        public List<string> Ids { get; set; }
        public bool BomPacKageTraMGetItems { get; set; }
        public int WhouseId { get; set; }
    }
}