using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetPrintersMethod : BaseMethod<Params.SelectParam>
    {
        public GetPrintersMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var res = GetReportServ().GetPrinters();

                var result = new ResultObject<List<string>>();
                result.Status = res != null && res.Length > 0;
                result.Message = "";
                result.Values = new List<string>(res);

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<string>>()
                {
                    Status = false,
                    Message = exc.Message,
                    Values = new List<string>()
                }.ToString();
            }
        }
    }
}