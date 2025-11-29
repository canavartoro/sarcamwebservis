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
    public class GetSevkiyatlarMethod : BaseMethod<Params.SelectParam>
    {
        public GetSevkiyatlarMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<List<SevkiyatInfo>>();
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ServiceRequestOfSelectParam param = new ServiceRequestOfSelectParam();
                param.Token = (MobileWhouseService.Token)serviceparam.Token;
                param.Value = new SelectParam();
                param.Value.DepotId = serviceparam.DepotId;
                param.Value.SearchEntity = serviceparam.SearchEntity;
                
                var res = GetMobileWhouse().GetSevkiyatlar(param);

                result.Status = res.Result;
                result.Message = !string.IsNullOrEmpty(res.Message) ? res.Message : string.Empty;
                result.Values = new List<SevkiyatInfo>();
                if (res.Value != null)
                    result.Values.AddRange(res.Value);
                else
                    result = new ResultObject<List<SevkiyatInfo>>();

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<SevkiyatInfo>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}
