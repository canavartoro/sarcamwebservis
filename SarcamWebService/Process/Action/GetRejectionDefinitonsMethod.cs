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
    public class GetRejectionDefinitonsMethod : BaseMethod<Params.SelectParam>
    {
        public GetRejectionDefinitonsMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<List<RejectionDefiniton>> jsonObject = new ResultObject<List<RejectionDefiniton>>();

                using (DataClient db = new DataClient())
                {
                    if (!db.Connect())
                    {
                        return new ResultObject<List<RejectionDefiniton>>()
                        {
                            Status = false,
                            Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
                        }.ToString();
                    }

                    var sql = new StringBuilder();
                    sql.Append(@"SELECT rejection_definiton_id ""id"",rejection_code ""code"",rejection_desc ""desc"",COALESCE(rejection_check,0) ""check"",COALESCE(last_accept,0) ""accept"" FROM zzzt_rejection_definiton WHERE ");
                    if (serviceparam.InfoId == 3) sql.Append(" rejection_check = 1 "); // red
                    if (serviceparam.InfoId == 2) sql.Append(" last_accept = 1 "); // sartli kabul
                    sql.Append(" ORDER BY rejection_code");

                    jsonObject.Values = db.Select<RejectionDefiniton>(sql.ToString());
                    jsonObject.Status = jsonObject.Values != null;
                    jsonObject.Message = db.Message;
                }
                return jsonObject.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<RejectionDefiniton>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}