using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetReferralOrderDetailsMethod : BaseMethod<Params.SelectParam>
    {
        public GetReferralOrderDetailsMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var _SParam = new UTerminalService.ServiceRequestOfSelectParam();
                _SParam.Token = (UTerminalService.Token)serviceparam.Token;
                _SParam.Value = new UTerminalService.SelectParam();
                _SParam.Value.DepotId = serviceparam.DepotId;
                _SParam.Value.InfoId = serviceparam.InfoId;
                _SParam.Value.IsItemPicking = 0;
                _SParam.Value.SearchEntity = serviceparam.SearchEntity;

                var res = GetUTerminalService().GetReferralOrders(_SParam);

                return new ResultObject<List<SarcamWebService.UTerminalService.ReferralInfo>>()
                {
                    Status = res != null ? res.Result : false,
                    Message = res != null ? res?.Message : "Sunucu hatası!",
                    Values = new List<UTerminalService.ReferralInfo>(res.Value)
                }.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<SarcamWebService.UTerminalService.ReferralInfo>>()
                {
                    Status = false,
                    Message = exc.Message,
                    Values = new List<UTerminalService.ReferralInfo>()
                }.ToString();
            }
        }
    }
}