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
    public class InsertRafHareketFisiDevamMethod : BaseMethod<RafHareketParam>
    {
        public InsertRafHareketFisiDevamMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ServiceRequestOfRafHareketInfo param = new ServiceRequestOfRafHareketInfo();
                param.Token = (Token)serviceparam.Token;
                param.Value = new RafHareketInfo();
                param.Value.RafHareketDetail = serviceparam.RafHareketDetail;
                param.Value.RafHareketMId = serviceparam.RafHareketMId;
                param.Value.WhouseId = serviceparam.WhouseId;
                param.Value.Whouse2Id = serviceparam.Whouse2Id;

                var res = GetMobileWhouse().InsertRafHareketFisiDevam(param);

                var result = new ResultObject<int>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = res.Value;

                return result.ToString();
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
}