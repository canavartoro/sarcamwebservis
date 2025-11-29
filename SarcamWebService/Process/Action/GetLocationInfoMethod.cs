using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetLocationInfoMethod : BaseMethod<Params.SelectParam>
    {
        public GetLocationInfoMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var _SParam = new UTerminalService.ServiceRequestOfItemSelectParam();
                _SParam.Token = (UTerminalService.Token)serviceparam.Token;
                _SParam.Value = new UTerminalService.ItemSelectParam();
                _SParam.Value.Barkod = serviceparam.Filter;
                _SParam.Value.DepotId = serviceparam.DepotId;

                var res = GetUTerminalService().GetLocationInfo(_SParam);

                return new ResultObject<SarcamWebService.UTerminalService.NameIdItem>()
                {
                    Status = res != null ? res.Result : false,
                    Message = res != null ? res?.Message : "Sunucu hatası!",
                    Values = res.Value
                }.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<SarcamWebService.UTerminalService.NameIdItem>()
                {
                    Status = false,
                    Message = exc.Message,
                    Values = null
                }.ToString();
            }
        }
    }
}