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
    public class SelectRafMethod : BaseMethod<Params.SelectParam>
    {
        public SelectRafMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<List<BranchWhouseModel>>();
                result.Values = new List<BranchWhouseModel>();
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var param = new ServiceRequestOfSelectParam();
                param.Token = (Token)serviceparam.Token;
                param.Value = new SelectParam();
                param.Value.DepotId = serviceparam.DepotId;
                param.Value.Filter = serviceparam.Filter;

                var res = GetMobileWhouse().GetRaflar(param);

                if (res != null)
                {
                    result.Status = res.Result;
                    result.Message = string.Concat("Sunucu hatası:", res.Message);
                    if (res.Result && res.Value != null)
                    {
                        for (int i = 0; i < res.Value.Length; i++)
                        {
                            result.Values.Add(new BranchWhouseModel { WhouseId = res.Value[i].Id, WhouseCode = res.Value[i].Name });
                        }
                    }
                }
                else
                {
                    result.Status = false;
                    result.Message = "Sunucu yanıt vermedi!";
                }

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<BranchWhouseModel>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }

}