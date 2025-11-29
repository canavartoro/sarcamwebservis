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
    public class SaveItemPickingDetailMethod : BaseMethod<Params.SaveItemPickingDetailParam>
    {
        public SaveItemPickingDetailMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<ItemPickingDetailResult>();
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var param = new ServiceRequestOfItemPickingSaveContext();
                param.Token = (MobileWhouseService.Token)serviceparam.Token;
                param.Value = (ItemPickingSaveContext)serviceparam;

                var res = GetMobileWhouse().SaveItemPickingDetail(param);

                result.Status = res.Result;
                result.Message = !string.IsNullOrEmpty(res.Message) ? res.Message : string.Empty;
                result.Values = res.Value;

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<ItemPickingDetailResult>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}