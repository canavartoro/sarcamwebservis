using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class HandsetBranchParametreMethod : BaseMethod<Params.SelectParam>
    {
        public HandsetBranchParametreMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var param = new UTerminalService.ServiceRequestOfInt32();
                param.Token = (UTerminalService.Token)serviceparam.Token;
                param.Value = serviceparam.Token.BranchId;

                var res = GetUTerminalService().HandsetBranchParametre(param);

                //var paletsayim = SarfCikisHelper.GetPaletSayim();//palet sayim ekrani iniden aliyor
                //var paletsayimokuma = SarfCikisHelper.GetPaletSayimOkuma();

                var result = new ResultObject<string>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = res.Value.Replace("True", "true").Replace("False", "false");
                //result.Values = string.Concat(res.Value.Replace("True", "true").Replace("False", "false"), Environment.NewLine,
                //    "Frm_SayimPackage", ";", "PALETSAYIM", ";", paletsayim.ToString().ToLower(), Environment.NewLine,
                //    "Frm_SayimPackage", ";", "PALETSAYIM_OKUMA", ";", paletsayimokuma.ToString(), Environment.NewLine);

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<string>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}