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
    public class GetSarcamLocationsMethod : BaseMethod<Params.SelectParam>
    {
        public GetSarcamLocationsMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<List<zzzt_sarcam_location>>();
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                using (var db = new DataClient())
                {
                    StringBuilder s = new StringBuilder();
                    s.AppendFormat(@"SELECT l.sarcam_location_id,l.location_code,l.description,l.whouse_id,whouse_code,wh.description whouse_desc
FROM ""uyumsoft"".""zzzt_sarcam_location"" l INNER JOIN invd_whouse wh ON l.whouse_id = wh.whouse_id
WHERE l.ispassive = 0 AND l.whouse_id = {0} ", serviceparam.DepotId);

                    if (!string.IsNullOrEmpty(serviceparam.Filter))
                    {
                        s.AppendFormat("AND (l.location_code LIKE '%{0}%' OR wh.whouse_code LIKE '%{0}%') ", serviceparam.Filter.Replace("'", "`"));
                    }

                    s.Append("ORDER BY wh.whouse_code");

                    result.Values = db.Select<zzzt_sarcam_location>(s.ToString());
                    result.Status = true;
                    result.Message = "";
                }

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<zzzt_sarcam_location>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}