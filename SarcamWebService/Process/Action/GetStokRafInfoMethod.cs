using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using SarcamWebService.Helpers;
using SarcamWebService.MobileWhouseService;
using SarcamWebService.Models;
using SarcamWebService.Process.Objects;

namespace SarcamWebService.Process.Action
{
    public class GetStokRafInfoMethod : BaseMethod<Params.SelectParam>
    {
        public GetStokRafInfoMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ServiceRequestOfStokRafSelectParam param = new ServiceRequestOfStokRafSelectParam();
                param.Token = (Token)serviceparam.Token;
                param.Value = new StokRafSelectParam();
                param.Value.LocationCode = serviceparam.Filter;
                param.Value.ItemCode = serviceparam.SearchEntity;
                param.Value.WhouseId = serviceparam.DepotId;

                var res = GetMobileWhouse().GetStokRafInfo(param);

                var result = new ResultObject<List<BhwItemModel>>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = new List<BhwItemModel>();
                if (res != null)
                {
                    for (int i = 0; i < res.Value.Length; i++)
                    {
                        BhwItemModel model = new BhwItemModel();
                        model.ItemCode = res.Value[i].ItemCode;
                        model.ItemName = res.Value[i].ItemName;
                        model.UnitName = res.Value[i].UnitCode;
                        model.WhouseCode = res.Value[i].LocationCode;
                        model.Qty = res.Value[i].Qty;
                        result.Values.Add(model);
                    }
                }

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<BhwItemModel>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}