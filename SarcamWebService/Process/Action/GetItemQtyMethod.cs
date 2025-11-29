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
    public class GetItemQtyMethod : BaseMethod<Params.SelectParam>
    {
        public GetItemQtyMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<List<RafSayimDetay>>();
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var param = new ServiceRequestOfSelectParam();
                param.Token = (MobileWhouseService.Token)serviceparam.Token;
                param.Value = new SelectParam();
                param.Value.DepotId = serviceparam.DepotId;
                param.Value.InfoId = serviceparam.InfoId;

                var res = GetMobileWhouse().GetItemQty(param);

                result.Status = res.Result;
                result.Message = !string.IsNullOrEmpty(res.Message) ? res.Message : string.Empty;
                result.Values = new List<RafSayimDetay>();
                if (res.Value != null)
                    result.Values.AddRange(res.Value);
                else
                    result = new ResultObject<List<RafSayimDetay>>();

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<RafSayimDetay>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}