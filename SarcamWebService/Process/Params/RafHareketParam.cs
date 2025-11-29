using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SarcamWebService.MobileWhouseService;

namespace SarcamWebService.Process.Params
{
    public class RafHareketParam : ServiceParam
    {
        public RafHareketD RafHareketDetail { get; set; }
        public int RafHareketMId { get; set; }
        public int WhouseId { get; set; }
        public int Whouse2Id { get; set; }
        public DateTime DocDate { get; set; }

        public int ItemId { get; set; }
        public int UnitId { get; set; }
        public int LocationId { get; set; }
        public int LocationId2 { get; set; }
        public decimal QtyPrm { get; set; }
    }
}