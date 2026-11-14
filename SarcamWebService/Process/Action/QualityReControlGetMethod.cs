

using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class QualityReControlGetMethod : BaseMethod<Params.SelectParam>
    {
        public QualityReControlGetMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<int> jsonObject = new ResultObject<int>();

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

                    var check = QualityControlHelper.Check(db, serviceparam.SearchEntity, serviceparam.InfoId);
                    jsonObject.Status = check.Ok;
                    jsonObject.Message = check.Message;
                    jsonObject.RowCount = check.Id;

                }
                return jsonObject.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<int>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }

    /*CREATE OR REPLACE FUNCTION "uyumsoft"."zz_sp_quality_re_control_get"("packageno" varchar)
   RETURNS TABLE("id" int4, "barcode" varchar) AS $BODY$
 DECLARE
 Packageid INTEGER DEFAULT 0;
 code VARCHAR DEFAULT '';
 whouseid INT;
 inpoutp INT;
 rev INT;

  BEGIN
    SELECT package_id,package_no,whouse_id,input_output,revort INTO Packageid,code,whouseid,inpoutp,rev
    FROM invd_package_m
    WHERE package_no = packageno;

    IF inpoutp = 2 THEN
       RETURN QUERY SELECT 0,'AMBALAJ ÇIKIŞ DURUMUNDADIR!'::VARCHAR;
    END IF;

    IF rev = 1 THEN
       RETURN QUERY SELECT 0,'AMBALAJ ÇÖZÜLMÜŞTÜR!'::VARCHAR;
    END IF;

    RETURN QUERY
    SELECT Packageid as id, code as barcode;
  END;
 $BODY$
   LANGUAGE plpgsql VOLATILE
   COST 100
   ROWS 1000*/
}