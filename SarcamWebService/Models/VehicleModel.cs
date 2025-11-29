using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Models
{
    public class VehicleModel
    {
        public int VehicleId { get; set; }
        public string Description { get; set; }
        public string LicensePlate { get; set; }

        public string DriverIdentifyNo { get; set; }
        public string DriverName { get; set; }
        public string DriverFamilyName { get; set; }
        public string DriverGsmNo { get; set; }
    }
}