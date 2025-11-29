using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using SarcamWebService.Helpers;
using SarcamWebService.MobileWhouseService;
using SarcamWebService.Process.Objects;
using SarcamWebService.Process.Params;

namespace SarcamWebService.Process.Action
{
    public class RafHareketIlkYuklemeMethod : BaseMethod<Params.SelectParam>
    {
        public RafHareketIlkYuklemeMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ServiceRequestOfDepoHareketParam param = new ServiceRequestOfDepoHareketParam();
                param.Token = (Token)serviceparam.Token;
                param.Value = new DepoHareketParam();
                param.Value.DepoId = serviceparam.DepotId;
                param.Value.HedefDepoId = serviceparam.InfoId;

                var res = GetMobileWhouse().RafHareketIlkYukleme(param);

                var result = new ResultObject<RafHareketM>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = res.Value;

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<RafHareketM>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}