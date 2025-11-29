using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using SarcamWebService.Helpers;
using SarcamWebService.MobileWhouseService;
using SarcamWebService.Process.Objects;
using SarcamWebService.Process.Params;

namespace SarcamWebService.Process.Action
{
    public class InsertRafHareketFisiFirstMethod : BaseMethod<RafHareketParam>
    {
        public InsertRafHareketFisiFirstMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ServiceRequestOfRafHareketM param = new ServiceRequestOfRafHareketM();
                param.Token = (Token)serviceparam.Token;
                param.Value = new RafHareketM();
                param.Value.WhouseId = serviceparam.WhouseId;
                param.Value.Whouse2Id = serviceparam.Whouse2Id;
                param.Value.DocDate = serviceparam.DocDate;
                param.Value.Whouse2Id = serviceparam.Whouse2Id;
                param.Value.RafHareketDetay = new RafHareketD();
                param.Value.RafHareketDetay.ItemId = serviceparam.ItemId;
                param.Value.RafHareketDetay.UnitId = serviceparam.UnitId;
                param.Value.RafHareketDetay.LocationId = serviceparam.LocationId;
                param.Value.RafHareketDetay.QtyPrm = serviceparam.QtyPrm;

                var res = GetMobileWhouse().InsertRafHareketFisiFirst(param);

                var result = new ResultObject<int>();
                result.Status = res.Result;
                result.Message = res.Message;
                if (res.Value != null)
                {
                    result.Values = (res.Value.Length > 0) ? res.Value[0] : 0;
                    result.RowCount = (res.Value.Length > 1) ? res.Value[1] : 0;
                }

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<int>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}