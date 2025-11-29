using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Models
{
    public class BarcodeTypeModel
    {
        public int INV_BARCODE_TYPE_ID { get; set; }
        public string INV_BARCODE_TYPE_CODE { get; set; }
        public string DESCRIPTION { get; set; }
    }
}