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
    public class DeleteItemPickingDetailMethod : BaseMethod<Params.SelectParam>
    {
        public DeleteItemPickingDetailMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var param = new ServiceRequestOfItemPickingDeleteInfo();
                param.Token = (MobileWhouseService.Token)serviceparam.Token;
                param.Value = new ItemPickingDeleteInfo();
                param.Value.DetailId = serviceparam.InfoId;
                param.Value.PackageTraDId = serviceparam.DepotId;

                var res = GetMobileWhouse().DeleteItemPickingDetail(param);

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