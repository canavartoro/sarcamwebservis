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
    public class GetTerminalParameterMethod : BaseMethod<Params.SelectParam>
    {
        public GetTerminalParameterMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<TerminalParameter> jsonObject = new ResultObject<TerminalParameter>();

                using (DataClient db = new DataClient())
                {
                    if (!db.Connect())
                    {
                        return new ResultObject<TerminalParameter>()
                        {
                            Status = false,
                            Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
                        }.ToString();
                    }

                    jsonObject.Values = db.Select<TerminalParameter>(TerminalParameter.SELECT_SQL)?.FirstOrDefault();
                    jsonObject.Status = jsonObject.Values != null;
                    jsonObject.Message = jsonObject.Values == null ? "Terminal parametresi tanımlı değil!" : db.Message;
                }
                return jsonObject.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<TerminalParameter>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}