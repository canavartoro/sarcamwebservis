using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Models
{
    public class PackageFilterModel
    {
        public int ProcessType { get; set; }
        public string PackageNo { get; set; }
        public int PackageDId { get; set; }
        public int WhouseId { get; set; }
        public int Whouse2Id { get; set; }
        public int LocationId { get; set; }
        public int PackageTypeId { get; set; }
        public string PackageTypeCode { get; set; }
        public DateTime DocDate { get; set; }
        public string DocNo { get; set; }
        public string Note { get; set; }
        public bool Print { get; set; }
        /// <summary>AMBALAJ_BUL ile birlikte çalıştırılacak kalite kontrolü (zz_sp_quality_re_control_get status). 0 = yok.</summary>
        public int QualityStatus { get; set; }
        public PackageDetailModel PackageM { get; set; }
        public List<PackageDetailModel> PackageDList { get; set; }
    }
}