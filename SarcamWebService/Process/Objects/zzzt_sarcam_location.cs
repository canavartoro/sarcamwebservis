using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Process.Objects
{
    public class zzzt_sarcam_location
    {
        public zzzt_sarcam_location() { }

        public int sarcam_location_id { get; set; }
        public string location_code { get; set; }
        public string description { get; set; }
        public int whouse_id { get; set; }
        public string whouse_code { get; set; }
        public string whouse_desc { get; set; }

    }
}