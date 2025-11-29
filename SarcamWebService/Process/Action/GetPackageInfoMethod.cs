using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetPackageInfoMethod : BaseMethod<Params.SelectParam>
    {
        public GetPackageInfoMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var result = new ResultObject<string>();

                var _SParam = new UTerminalService.ServiceRequestOfItemPickingParam();
                _SParam.Token = (UTerminalService.Token)serviceparam.Token;
                _SParam.Value = new UTerminalService.ItemPickingParam();
                _SParam.Value.WhouseId = serviceparam.DepotId;
                _SParam.Value.PackageNo = serviceparam.Filter;

                var res = GetUTerminalService().GetPackageInfo(_SParam);

                if (res.Result && res.Value != null)
                {
                    result.RowCount = res.Value.PackageDId;
                    result.Values = res.Value.PackageNo;
                }

                result.Status = res.Result;
                result.Message = res.Message;

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<string>()
                {
                    Status = false,
                    Message = exc.Message,
                    Values = ""
                }.ToString();
            }
        }
    }
}