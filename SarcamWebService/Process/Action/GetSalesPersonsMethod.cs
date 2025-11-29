using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetSalesPersonsMethod : BaseMethod<Params.SelectParam>
    {
        public GetSalesPersonsMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var _SParam = new UTerminalService.ServiceRequestOfInt32();
                _SParam.Token = (UTerminalService.Token)serviceparam.Token;
                _SParam.Value = 1;

                var res = GetUTerminalService().GetSalesPersons(_SParam);

                return new ResultObject<List<SarcamWebService.UTerminalService.SalesPersonInfo>>()
                {
                    Status = res != null ? res.Result : false,
                    Message = res != null ? res?.Message : "Sunucu hatası!",
                    Values = new List<UTerminalService.SalesPersonInfo>(res.Value)
                }.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<SarcamWebService.UTerminalService.SalesPersonInfo>>()
                {
                    Status = false,
                    Message = exc.Message,
                    Values = new List<UTerminalService.SalesPersonInfo>()
                }.ToString();
            }
        }
    }
}