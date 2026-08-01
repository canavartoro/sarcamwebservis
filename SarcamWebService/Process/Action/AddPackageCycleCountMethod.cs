using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Models;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class AddPackageCycleCountMethod : BaseMethod<Params.SelectParam>
    {
        public AddPackageCycleCountMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<List<PackageDetailModel>> jsonObject = new ResultObject<List<PackageDetailModel>>();

                using (DataClient db = new DataClient())
                {
                    if (!db.Connect())
                    {
                        return new ResultObject<int>()
                        {
                            Status = false,
                            Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
                        }.ToString();
                    }

                    //var packageInfs = db.Select<PackageLiteInfo>($"SELECT pk.package_id,pk.whouse_id,wh.whouse_code,pk.input_output,pk.revort,pk.item_id,pk.has_detail FROM invd_package_m pk INNER JOIN invd_whouse wh ON pk.whouse_id = wh.whouse_id WHERE pk.package_no = '{serviceparam.SearchEntity}'");
                    //if (packageInfs != null && packageInfs.Count > 0)
                    //{
                        //if (packageInfs[0].whouse_id != serviceparam.DepotId)
                        //{
                        //    return new JsonObject<List<PackageDetailModel>>()
                        //    {
                        //        Status = false,
                        //        Message = $"Ambalaj deposunu kontrol edin! {packageInfs[0].whouse_code}"
                        //    }.ToString();
                        //}
                        /*if (packageInfs[0].revort == 1)
                        {
                            return new ResultObject<List<PackageDetailModel>>()
                            {
                                Status = false,
                                Message = $"Ambalaj çözülmüş! {serviceparam.SearchEntity}"
                            }.ToString();
                        }
                        if (packageInfs[0].has_detail == 0)
                        {
                            if (db.Count($"SELECT COUNT(*) FROM invd_bwh_item WHERE whouse_id = {serviceparam.DepotId} AND item_id = {packageInfs[0].item_id} AND branch_id = {serviceparam.Token.BranchId}") == 0)
                            {
                                return new ResultObject<List<PackageDetailModel>>()
                                {
                                    Status = false,
                                    Message = $"Depo Stok Tanımı yok! {serviceparam.SearchEntity}"
                                }.ToString();
                            }
                        }
                        else
                        {
                            if (packageInfs[0].whouse_id != serviceparam.DepotId)
                            {
                                return new ResultObject<List<PackageDetailModel>>()
                                {
                                    Status = false,
                                    Message = $"Ambalaj deposunu kontrol edin! {packageInfs[0].whouse_code}"
                                }.ToString();
                            }
                            //var packageDInfs = db.Select<PackageDLiteInfo>($@"SELECT pd.package_d_id,pd.item_id,pd.package_id,bwh.bwh_item_id,pm.package_no FROM invd_package_d pd LEFT JOIN 
                            //invd_bwh_item bwh ON pd.item_id = bwh.item_id AND bwh.whouse_id = {serviceparam.DepotId} AND bwh.branch_id = {serviceparam.Token.BranchId} INNER JOIN invd_package_m pm ON pd.package_id = pm.package_id
                            //WHERE pd.package_m_id = {packageInfs[0].package_id}");
                            //                            if (packageDInfs != null && packageDInfs.Count > 0)
                            //                            {
                            //                                var errors = packageDInfs.Where(x => x.bwh_item_id == 0).Select(x => x.package_no);
                            //                                if (errors != null && errors.Count() > 0)
                            //                                {
                            //                                    return new JsonObject<List<PackageDetailModel>>()
                            //                                    {
                            //                                        Status = false,
                            //                                        Message = $"Depo stok tanımı olmayan Ambalajlar var! {string.Join(",", errors)}"
                            //                                    }.ToString();
                            //                                }
                            //                            }
                        }
                        //if (packageInfs[0].input_output == 2)
                        //{
                        //    return new JsonObject<List<PackageDetailModel>>()
                        //    {
                        //        Status = false,
                        //        Message = $"Ambalaj çıkış durumunda! {serviceparam.SearchEntity}"
                        //    }.ToString();
                        //}*/
                    //}
                    //else
                    //{
                    //    return new ResultObject<List<PackageDetailModel>>()
                    //    {
                    //        Status = false,
                    //        Message = $"Ambalaj bulunamadı! {serviceparam.SearchEntity}"
                    //    }.ToString();
                    //}


                    if (serviceparam.GetBaseInfo)
                    {
                        jsonObject.Status = db.Execute($"DELETE FROM zz_package_cycle_count_d WHERE package_cycle_count_m_id = {serviceparam.InfoId} AND package_no = '{serviceparam.SearchEntity}'");
                        jsonObject.Message = db.Message;
                    }
                    else
                    {
                        /*if (Convert.ToInt32(db.ExecuteScalar($"SELECT COUNT(*) FROM zz_package_cycle_count_d WHERE package_no = '{serviceparam.SearchEntity}'")) > 0)
                        {
                            return new ResultObject<List<PackageDetailModel>>()
                            {
                                Status = false,
                                Message = $"Ambalaj bu sayımda daha önce okutulmuştur! {serviceparam.SearchEntity}"
                            }.ToString();
                        }*/
                        var errmsg = db.ExecuteScalar($@"SELECT ""uyumsoft"".""zzf_check_cycle_package""('{serviceparam.SearchEntity}',{serviceparam.DepotId},{serviceparam.Token.UserId},{serviceparam.InfoId},{serviceparam.IsItemPicking})");
                        if (!object.ReferenceEquals(errmsg, null) && !string.IsNullOrEmpty(errmsg.ToString()))
                        {
                            return new ResultObject<List<PackageDetailModel>>()
                            {
                                Status = false,
                                Message = errmsg.ToString()
                            }.ToString();
                        }
                        jsonObject.Status = true;

						//jsonObject.Status = db.Execute($"INSERT INTO zz_package_cycle_count_d (create_user_id,create_date,package_cycle_count_m_id,co_id,branch_id,package_no,whouse_id,bwh_location_id) VALUES ({serviceparam.Token.UserId},NOW(),{serviceparam.InfoId},{serviceparam.Token.CoId},{serviceparam.Token.BranchId},'{serviceparam.SearchEntity}',{serviceparam.DepotId},{serviceparam.IsItemPicking}) ");
					}
                    jsonObject.Message = db.Message;

                    if(serviceparam.Filter == "T")
                    {
						jsonObject.Values = db.Select<PackageDetailModel>(string.Format(PackageDetailModel.SQL_STRING, serviceparam.InfoId));
						if (jsonObject.Values != null)
						{
							jsonObject.RowCount = jsonObject.Values.Sum(x => x.Adet);
						}
					}
                    else
                    {
						jsonObject.Values = db.Select<PackageDetailModel>(string.Format(@"SELECT SUM(""Adet"") ""Adet"",SUM(""Qty"") ""Qty"",SUM(""Tare"") ""Tare"",SUM(""NetWeight"") ""NetWeight"",SUM(""GrossWeight"") ""GrossWeight"" FROM zzv_package_cycle_count_d WHERE package_cycle_count_m_id = {0}", serviceparam.InfoId));
						if (jsonObject.Values != null)
						{
							jsonObject.RowCount = 1;
						}
					}

                }
                return jsonObject.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<PackageDetailModel>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }

    class PackageLiteInfo
    {
        public PackageLiteInfo() { }

        public int package_id { get; set; }
        public int whouse_id { get; set; }
        public int whouse_code { get; set; }
        public int input_output { get; set; }
        public int revort { get; set; }
        public int has_detail { get; set; }
        public int item_id { get; set; }
    }
    public class PackageDLiteInfo
    {
        public PackageDLiteInfo() { }

        public int package_d_id { get; set; }
        public int item_id { get; set; }
        public int package_id { get; set; }
        public int bwh_item_id { get; set; }
        public string package_no { get; set; }
    }
}

/*
 CREATE OR REPLACE FUNCTION "uyumsoft"."zzf_check_cycle_package"("ppackageno" text, "whouseid" int4, "userid" int4)
  RETURNS "pg_catalog"."text" AS $BODY$
/*El Terminali Sayım Ekranında okutulan barkodun depo, stok kodu, detay var, çözüldü vb.
alanlarını kontrol eden fonksiyon*\

DECLARE
  PackageId INT;
PWhouseId INT;
PItemId INT;
PHasDetail INT;
PRevort INT;
errmessage text DEFAULT '';
rec_package RECORD;
Count_Whouse INT;
Count_Package INT;

BEGIN

  SELECT
      COUNT(*) INTO Count_Package
   FROM zz_package_cycle_count_d ccd
   WHERE ccd.package_no = ppackageno;
IF(COALESCE(Count_Package, 0) > 0) THEN
   RETURN 'Okutulalan Barkod Daha Önce Sayılmıştır!';
END IF;

SELECT
      pm.package_id,
      pm.has_detail,
      pm.whouse_id,
      pm.item_id,
      pm.revort
   INTO PackageId, PHasDetail, PWhouseId, PItemId, PRevort
   FROM invd_package_m pm
   WHERE pm.package_no = ppackageno;

IF(PRevort = 1) THEN
   RETURN 'Okutulalan Ambalaj Çözülmüştür, Sayılamaz!';
END IF;

IF(PHasDetail = 0) THEN
   SELECT
        count(*) INTO Count_Whouse
      FROM invd_bwh_item ibi
      WHERE ibi.item_id = PItemId AND ibi.whouse_id = whouseid;

IF(COALESCE(Count_Whouse, 0) = 0) THEN
   RETURN 'Okutulalan Makara Sayım Yapılan Depoda Tanımlı Değildir!';
END IF;
END IF;

IF(PHasDetail = 1) THEN
      IF(PWhouseId<> whouseid) THEN
         RETURN 'Okutulalan Palet Sayım Yapılan Depoda Tanımlı Değildir!';
END IF;
FOR rec_package IN
         --Palet detaylarıbu bulduğumuz sorgu
         SELECT
           COUNT(ibi.whouse_id) AS CountWhouse,
     pm1.input_output     AS p_input_output,
     pm1.has_detail       AS p_has_detail,
     pm1.revort           AS p_revort,
     pm1.whouse_id        AS p_whouse_id,
     pm1.package_id       AS p_package_id,
     pm1.package_no       AS p_package_no,
     pm2.package_id       AS package_id,
     pm2.package_no       AS package_no,
     pm2.input_output     AS input_output,
     pm2.has_detail       AS has_detail,
     pm2.revort           AS revort,
     pm2.whouse_id        AS whouse_id,
     pm2.item_id          AS item_id,
     ibi.whouse_id        AS p_whouse_id
         FROM invd_package_m       pm1
         LEFT JOIN invd_package_d  pd1 ON pd1.package_m_id = pm1.package_id
         LEFT JOIN invd_package_m  pm2 ON pm2.package_id = pd1.package_id
         --LEFT JOIN invd_package_d pd2 ON pd2.package_m_id = pm2.package_id
         --LEFT JOIN invd_package_m pm3 ON pm3.package_id = pd2.package_id
         LEFT JOIN invd_bwh_item   ibi ON ibi.item_id = COALESCE(pm2.item_id, pm1.item_id) AND ibi.whouse_id = whouseid
         WHERE
           pm1.package_no = ppackageno
         GROUP BY
           pm1.input_output, pm1.has_detail, pm1.revort, pm1.whouse_id, pm1.package_id, pm1.package_no,
     pm2.package_id, pm2.package_no, pm2.input_output, pm2.has_detail, pm2.revort, pm2.whouse_id, pm2.item_id, ibi.whouse_id
      LOOP
         --RAISE NOTICE 'Depo Adet: %', rec_package.CountWhouse;
IF COALESCE(rec_package.CountWhouse, 0) = 0 THEN
   RETURN 'Okutulalan Palet içindeki Stok Kartı Sayım Yapılan Depoda Tanımlı Değildir!';
END IF;
END LOOP;
RETURN errmessage;
END IF;

RETURN errmessage;
END;
$BODY$
  LANGUAGE plpgsql VOLATILE
  COST 100
 */