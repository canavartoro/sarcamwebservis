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
    public class CreateNewPackageMethod : BaseMethod<Params.SelectParam>
    {
        public CreateNewPackageMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<MobileWhouseService.PackageInfo>();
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

                var res = GetMobileWhouse().CreateNewPackage(param);

                result.Status = res.Result;
                result.Message = !string.IsNullOrEmpty(res.Message) ? res.Message : string.Empty;
                result.Values = res.Value;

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