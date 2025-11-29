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
    public class QualityReControlMethod : BaseMethod<Params.SelectParam>
    {
        public QualityReControlMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<string> jsonObject = new ResultObject<string>();

                using (DataClient db = new DataClient())
                {
                    if (!db.Connect())
                    {
                        return new ResultObject<string>()
                        {
                            Status = false,
                            Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
                        }.ToString();
                    }

                    var str = db.ExecuteScalar($@"SELECT uyumsoft.zz_create_lqcorder_for_packagebreak (0, {serviceparam.InfoId},{serviceparam.Token.UserId},1)");
                    jsonObject.Status = true;
                    if (str != null)
                    {
                        jsonObject.Values = str.ToString();
                    }
                    else
                    {
                        jsonObject.Values = "Server hatası!";
                    }
                    jsonObject.Message = db.Message;
                }
                return jsonObject.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<string>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}