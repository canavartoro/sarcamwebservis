using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetPackageMControlMethod : BaseMethod<Params.SelectParam>
    {
        public GetPackageMControlMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                UTerminalService.ServiceRequestOfInGetPacKageM _InGetPacKageM = new UTerminalService.ServiceRequestOfInGetPacKageM();
                _InGetPacKageM.Token = (UTerminalService.Token)serviceparam.Token;
                _InGetPacKageM.Value = new UTerminalService.InGetPacKageM();
                _InGetPacKageM.Value.PackageNo = serviceparam.SearchEntity;
                _InGetPacKageM.Value.WhouseId = serviceparam.DepotId;
                var res = GetUTerminalService().GetPackageMControl(_InGetPacKageM);

                var result = new JsonObject<UTerminalService.OutPacKageD>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = res.Value;

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new JsonObject<UTerminalService.OutPacKageD>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}