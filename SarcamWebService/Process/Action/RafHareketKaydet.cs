using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using SarcamWebService.Helpers;
using SarcamWebService.MobileWhouseService;
using SarcamWebService.Process.Objects;

namespace SarcamWebService.Process.Action
{
    public class RafHareketKaydet : BaseMethod<Params.SelectParam>
    {
        public RafHareketKaydet(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ServiceRequestOfInt32 param = new ServiceRequestOfInt32();
                param.Token = (Token)serviceparam.Token;
                param.Value = serviceparam.InfoId;

                var res = GetMobileWhouse().RafHareketKaydet(param);

                var result = new JsonObject<bool>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = res.Value;

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new JsonObject<bool>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}