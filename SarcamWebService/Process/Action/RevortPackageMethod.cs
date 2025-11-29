using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using SarcamWebService.UTerminalService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class RevortPackageMethod : BaseMethod<Params.SelectParam>
    {
        public RevortPackageMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ServiceRequestOfPackageDetail param = new ServiceRequestOfPackageDetail();
                param.Token = (UTerminalService.Token)serviceparam.Token;
                param.Value = new PackageDetail();
                param.Value.PackageMId = serviceparam.InfoId;
                param.Value.PackageNo = serviceparam.SearchEntity;
                param.Value.WhouseId = serviceparam.DepotId;

                var res = GetUTerminalService().RevortPackage(param);

                var result = new ResultObject<string>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = res.Value;

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<string>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}