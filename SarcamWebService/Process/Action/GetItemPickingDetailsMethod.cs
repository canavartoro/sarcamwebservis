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
    public class GetItemPickingDetailsMethod : BaseMethod<Params.SelectParam>
    {
        public GetItemPickingDetailsMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<ItemPickingDetailInfo>();
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ServiceRequestOfItemPickingSelectParam param = new ServiceRequestOfItemPickingSelectParam();
                param.Token = (Token)serviceparam.Token;
                param.Value = new ItemPickingSelectParam();
                param.Value.DepotId = serviceparam.DepotId;
                param.Value.MasterId = serviceparam.InfoId;

                var res = GetMobileWhouse().GetItemPickingDetails(param);

                result.Status = res.Result;
                result.Message = !string.IsNullOrEmpty(res.Message) ? res.Message : string.Empty;
                if (res.Value != null)
                    result.Values = res.Value;
                else
                    result = new ResultObject<ItemPickingDetailInfo>();

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<ItemPickingDetailInfo>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}