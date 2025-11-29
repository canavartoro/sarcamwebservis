using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Process.Objects
{
    public class RejectionDefiniton
    {
        public RejectionDefiniton() { }
        public int id { get; set; }//rejection_definiton_id
        public string code { get; set; }//rejection_code
        public string desc { get; set; }//rejection_desc
        public bool check { get; set; } // rejection_check //red
        public bool accept { get; set; }//last_accept  //şartlı kabul
    }
}