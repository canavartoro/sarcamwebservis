using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetVehicleOutListMethod : BaseMethod<Params.SelectParam>
    {
        public GetVehicleOutListMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<List<UTerminalService.VehicleOut>>();
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var GetVehicleListResult = GetUTerminalService().GetVehicleList(new SarcamWebService.UTerminalService.ServiceRequestOfInt32
                {
                    Token = (UTerminalService.Token)serviceparam.Token,
                    Value = 0
                });

                result.Status = GetVehicleListResult.Result;
                result.Message = !string.IsNullOrEmpty(GetVehicleListResult.Message) ? GetVehicleListResult.Message : string.Empty;
                if (GetVehicleListResult.Value != null)
                    result.Values = new List<UTerminalService.VehicleOut>(GetVehicleListResult.Value);
                else
                    result = new ResultObject<List<UTerminalService.VehicleOut>>();

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<UTerminalService.VehicleOut>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}