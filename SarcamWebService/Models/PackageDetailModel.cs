using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Models
{
    public class PackageDetailModel
    {
        //        public const string SQL_STRING = @"SELECT d.package_cycle_count_d_id ""PackageDId"", d.package_no ""PackageNo"", d.bwh_location_id ""LocationId"",m.package_id ""PackageMId"",
        //m.gross_weight ""GrossWeight"",m.net_weight ""NetWeight"",m.tare ""Tare"",m.qty ""Qty"",m.package_type_id,t.package_type_code ""Note"",package_cycle_count_m_id,CASE WHEN (SELECT COUNT(*) FROM invd_package_d pd WHERE pd.package_id = m.package_id) = 0 THEN 
        //(SELECT COUNT(*) FROM invt_package_tra_m pt INNER JOIN invt_package_tra_d pd ON pt.package_tra_m_id = pd.package_tra_m_id WHERE pt.package_no = m.package_no) ELSE (SELECT COUNT(*) FROM invd_package_d pd WHERE pd.package_id = m.package_id) END ""Makara"" 
        //FROM zz_package_cycle_count_d d LEFT JOIN invd_package_m m ON d.package_no = m.package_no LEFT JOIN
        //invd_package_type t ON m.package_type_id = t.package_type_id WHERE package_cycle_count_m_id = {0} ";

        public const string SQL_STRING = @"SELECT * FROM ""uyumsoft"".""zzv_package_cycle_count_d"" WHERE package_cycle_count_m_id = {0}";

        /// <summary>Sayım özeti: tek satır. Adet = toplam ambalaj (palet içleri dahil), PaletAdet = okutulan palet, BarkodAdet = okutulan barkod.</summary>
        public const string SUMMARY_SQL_STRING = @"SELECT SUM(""Adet"") ""Adet"", SUM(""Qty"") ""Qty"", SUM(""Tare"") ""Tare"", SUM(""NetWeight"") ""NetWeight"", SUM(""GrossWeight"") ""GrossWeight"",
COUNT(*) FILTER (WHERE ""Tip"" = 'Palet') ""PaletAdet"", COUNT(*) ""BarkodAdet""
FROM ""uyumsoft"".""zzv_package_cycle_count_d"" WHERE package_cycle_count_m_id = {0}";

        /// <summary>Detay listesinde her satır bir okutulan barkoddur; özet sayaçlarını satır bazında doldurur.</summary>
        public static void FillCounts(List<PackageDetailModel> list)
        {
            if (list == null) return;
            foreach (var item in list)
            {
                item.BarkodAdet = 1;
                item.PaletAdet = string.Equals(item.Tip, "Palet", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            }
        }

        //        public const string SQL_STRING = @"SELECT
        //  d.package_cycle_count_d_id ""PackageDId"",
        //  d.package_no ""PackageNo"",
        //  case
        //    when m2.package_id is not null then 'Palet'
        //    else 'Makara'
        //  end ""Tip"",
        //    case
        //    when m2.package_id is not null then (select count(*) from invd_package_d pd where pd.package_m_id = m2.package_id)
        //    else 1
        //  end ""Adet"",
        //  d.bwh_location_id ""LocationId"",
        //  m.package_id ""PackageMId"",
        //  m.gross_weight ""GrossWeight"",
        //  m.net_weight ""NetWeight"",
        //  m.tare ""Tare"",
        //  m.qty ""Qty"",
        //  m.package_type_id,
        //  t.package_type_code ""Note"",
        //  d.package_cycle_count_m_id
        //FROM
        //  zz_package_cycle_count_d d
        //  LEFT JOIN invd_package_m m ON d.package_no = m.package_no and m.has_detail = 0
        //  LEFT JOIN invd_package_m m2 ON d.package_no = m2.package_no and m2.has_detail = 1
        //  --left JOIN invd_package_d pd on
        //  LEFT JOIN invd_package_type t ON m.package_type_id = t.package_type_id
        //WHERE
        //  package_cycle_count_m_id = {0} ";

        public string PackageNo { get; set; }
        public int PackageMId { get; set; }
        public int PackageDId { get; set; }
        public int LineNo { get; set; }
        public int ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public int UnitId { get; set; }
        public string UnitCode { get; set; }
        public decimal Qty { get; set; }
        public int LotId { get; set; }
        public string LotCode { get; set; }
        public int LocationId { get; set; }
        public bool Selected { get; set; } = false;

        public int ItemAttribute1Id { get; set; }
        public string ItemAttribute1Code { get; set; }
        public int ItemAttribute2Id { get; set; }
        public string ItemAttribute2Code { get; set; }
        public int ItemAttribute3Id { get; set; }
        public string ItemAttribute3Code { get; set; }
        public int QualityId { get; set; }
        public string QualityCode { get; set; }
        public int ColorId { get; set; }
        public string ColorCode { get; set; }
        public bool HasDetail { get; set; } = false;
        public bool Revort { get; set; } = false;
        public int EntityId { get; set; }
        public string EntityName { get; set; }
        public int PackageTypeId { get; set; }
        public int FreePrmMId { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
        public decimal QtyFreePrm { get; set; }
        public decimal QtyFreeSec { get; set; }
        public decimal Tare { get; set; }
        public string Note { get; set; }
        public int Adet { get; set; }
        public string Tip { get; set; }
        public int PaletAdet { get; set; }
        public int BarkodAdet { get; set; }
        /// <summary>true: kalite kontrolü (PackageFilterModel.QualityStatus) bu istekte yapıldı ve geçti.</summary>
        public bool QualityChecked { get; set; }
    }
}