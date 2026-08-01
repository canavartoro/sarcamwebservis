using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Models;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetPackageCycleCountMethod : BaseMethod<Params.SelectParam>
    {
        public GetPackageCycleCountMethod(HttpContext context) : base(context) { }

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


                    using (var table = db.FillTable($@"SELECT package_cycle_count_m_id,doc_no,TO_CHAR(doc_date, 'DD/MM/YYYY') docdate FROM zz_package_cycle_count_m WHERE create_user_id = {serviceparam.Token.UserId} AND whouse_id = {serviceparam.DepotId} AND is_closed = 0 LIMIT 1"))
                    {
                        if (table != null && table.Rows.Count > 0)
                        {
                            jsonObject.Status = true;

                            jsonObject.RowCount = Convert.ToInt32(table.Rows[0][0]);

							jsonObject.Values = db.Select<PackageDetailModel>(string.Format(@"SELECT SUM(""Adet"") ""Adet"",SUM(""Qty"") ""Qty"",SUM(""Tare"") ""Tare"",SUM(""NetWeight"") ""NetWeight"",SUM(""GrossWeight"") ""GrossWeight"" FROM zzv_package_cycle_count_d WHERE package_cycle_count_m_id = {0}", jsonObject.RowCount));


							//jsonObject.Values = db.Select<PackageDetailModel>(string.Format(PackageDetailModel.SQL_STRING, jsonObject.RowCount)); 
                            jsonObject.Message = $"{table.Rows[0][1].ToString()};{table.Rows[0][2].ToString()}";
                            //if (jsonObject.Values != null)
                            //{
                            //    jsonObject.RowCount = jsonObject.Values.Sum(x => x.Adet);
                            //}
                        }
                        else
                        {
                            var is_count_with_location = serviceparam.InfoId == 1 ? "1" : "0";
                            var table2 = db.FillTable($@"INSERT INTO zz_package_cycle_count_m (create_user_id,create_date,co_id,branch_id,doc_date,doc_no,whouse_id,is_count_with_location,is_closed,note1) VALUES 
({serviceparam.Token.UserId},NOW(),{serviceparam.Token.CoId},{serviceparam.Token.BranchId},CURRENT_DATE,CONCAT('SY', LPAD(((CURRVAL('zz_package_cycle_count_m_package_cycle_count_m_id_seq'::REGCLASS))::CHARACTER VARYING)::TEXT, 12, '0'::TEXT)),{serviceparam.DepotId},'{is_count_with_location}',0,'El Terminali')
RETURNING package_cycle_count_m_id,doc_no,TO_CHAR(doc_date, 'DD/MM/YYYY')");

                            if (table2 != null && table2.Rows.Count > 0)
                            {
                                jsonObject.Status = true;
                                jsonObject.RowCount = Convert.ToInt32(table2.Rows[0][0]);
                                jsonObject.Message = $"{table2.Rows[0][1].ToString()};{table2.Rows[0][2].ToString()}";
                            }
                            else
                                jsonObject.Status = false;
                            jsonObject.Values = new List<PackageDetailModel>();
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
}/*
CREATE SEQUENCE "uyumsoft"."zz_package_cycle_count_m_package_cycle_count_m_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

--SELECT setval('"uyumsoft"."invt_package_cycle_count_m_package_cycle_count_m_id_seq"', 24, true);

--ALTER SEQUENCE "uyumsoft"."invt_package_cycle_count_m_package_cycle_count_m_id_seq"
--OWNED BY "uyumsoft"."invt_package_cycle_count_m"."package_cycle_count_m_id";

ALTER SEQUENCE "uyumsoft"."zz_package_cycle_count_m_package_cycle_count_m_id_seq" OWNER TO "uyum";


CREATE TABLE "uyumsoft"."zz_package_cycle_count_m" (
  "package_cycle_count_m_id" int4 NOT NULL DEFAULT nextval('zz_package_cycle_count_m_package_cycle_count_m_id_seq'::regclass),
  "create_user_id" int4,
  "update_user_id" int4,
  "create_date" timestamp(6),
  "update_date" timestamp(6),
  "co_id" int4 NOT NULL,
  "branch_id" int4 NOT NULL,
  "doc_date" timestamp(6) NOT NULL,
  "doc_no" varchar(15) COLLATE "pg_catalog"."default" NOT NULL,
  "whouse_id" int4 NOT NULL,
  "is_count_with_location" int2,
	"is_closed" int2 DEFAULT 0,
  "note1" varchar(50) COLLATE "pg_catalog"."default",
  "note_large" varchar(1000) COLLATE "pg_catalog"."default",
  CONSTRAINT "zz_package_cycle_count_m_pkey" PRIMARY KEY ("package_cycle_count_m_id")
);

ALTER TABLE "uyumsoft"."zz_package_cycle_count_m" OWNER TO "uyum";


CREATE SEQUENCE "uyumsoft"."zz_package_cycle_count_d_package_cycle_count_d_id_seq" 
INCREMENT 1
MINVALUE  1
MAXVALUE 2147483647
START 1
CACHE 1;

--SELECT setval('"uyumsoft"."invt_package_cycle_count_d_package_cycle_count_d_id_seq"', 125, true);

--ALTER SEQUENCE "uyumsoft"."invt_package_cycle_count_d_package_cycle_count_d_id_seq"
--OWNED BY "uyumsoft"."invt_package_cycle_count_d"."package_cycle_count_d_id";

ALTER SEQUENCE "uyumsoft"."zz_package_cycle_count_d_package_cycle_count_d_id_seq" OWNER TO "uyum";


CREATE TABLE "uyumsoft"."zz_package_cycle_count_d" (
  "package_cycle_count_d_id" int4 NOT NULL DEFAULT nextval('zz_package_cycle_count_d_package_cycle_count_d_id_seq'::regclass),
  "create_user_id" int4,
  "update_user_id" int4,
  "create_date" timestamp(6),
  "update_date" timestamp(6),
  "package_cycle_count_m_id" int4 NOT NULL,
  "co_id" int4 NOT NULL,
  "branch_id" int4 NOT NULL,
  "package_no" varchar(50) COLLATE "pg_catalog"."default",
  "bwh_location_id" int4,
  CONSTRAINT "zz_package_cycle_count_d_pkey" PRIMARY KEY ("package_cycle_count_d_id")
);

ALTER TABLE "uyumsoft"."zz_package_cycle_count_d"   OWNER TO "uyum";

CREATE UNIQUE INDEX "zix_un_package_cycle_count_d" ON "uyumsoft"."zz_package_cycle_count_d" USING btree (
  "package_cycle_count_m_id" "pg_catalog"."int4_ops" ASC NULLS LAST,
  "package_no" COLLATE "pg_catalog"."default" "pg_catalog"."text_ops" ASC NULLS LAST
);



INSERT INTO (create_user_id,create_date,package_cycle_count_m_id,co_id,branch_id,package_no,bwh_location_id) VALUES (1,NOW(),1,7,7,'',123) 


SELECT * FROM zz_package_cycle_count_m WHERE create_user_id = 0 AND is_closed = 0


INSERT INTO zz_package_cycle_count_m (create_user_id,create_date,co_id,branch_id,doc_date,doc_no,whouse_id,is_count_with_location,is_closed,note1) VALUES 
(1,NOW(),1,1,CURRENT_DATE,CONCAT('SY', LPAD(((CURRVAL('zz_package_cycle_count_m_package_cycle_count_m_id_seq'::REGCLASS))::CHARACTER VARYING)::TEXT, 12, '0'::TEXT)),123,1,0,'El Terminali')
RETURNING package_cycle_count_m_id


SELECT * FROM zz_package_cycle_count_d WHERE package_cycle_count_m_id = 0




 
 */
