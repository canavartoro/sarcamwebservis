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
    public class GetItemInfoMethod : BaseMethod<Params.SelectParam>
    {
        public GetItemInfoMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ServiceRequestOfItemSelectParam param = new ServiceRequestOfItemSelectParam();
                param.Token = (Token)serviceparam.Token;
                param.Value = new ItemSelectParam();
                param.Value.Barkod = serviceparam.Filter;
                param.Value.DepotId = serviceparam.DepotId;

                var res = GetMobileWhouse().GetItemInfo(param);

                var result = new ResultObject<KmkTransferDInfo>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = new KmkTransferDInfo();
                if (res.Value != null)
                {
                    result.Values.ItemId = res.Value.Id;
                    result.Values.ItemCode = res.Value.Name;
                    result.Values.ItemName = res.Value.Description;
                    result.Values.Qty = res.Value.StokMultiplier;
                    result.Values.UnitId = res.Value.UnitId;
                    result.Values.LotId = res.Value.ReadUnitId;
                    result.Values.UnitCode = res.Value.UnitCode;
                    result.Values.LotCode = res.Value.ReadUnitCode;
                }


                /*
                        Id = itemId,
                        Name = itemCode,
                        Description = description,
                        StokMultiplier = multiplier,
                        UnitId = unitId,
                        ReadUnitId = unit2Id,
                        UnitCode = unitCode,
                        ReadUnitCode = readUnitCode
                 */

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<KmkTransferDInfo>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}