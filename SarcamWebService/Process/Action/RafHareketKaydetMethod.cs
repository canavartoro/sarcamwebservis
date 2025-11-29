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
    public class RafHareketKaydetMethod : BaseMethod<Params.SelectParam>
    {
        public RafHareketKaydetMethod(HttpContext context) : base(context) { }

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

                var result = new ResultObject<bool>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = res.Value;

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<bool>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}