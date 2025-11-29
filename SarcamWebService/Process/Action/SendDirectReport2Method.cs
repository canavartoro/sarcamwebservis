using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Models;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class SendDirectReport2Method : BaseMethod<Params.SelectParam>
    {
        public SendDirectReport2Method(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var result = new ResultObject<string>();

                using (DataClient db = new DataClient())
                {
                    if (!db.Connect())
                    {
                        return new ResultObject<string>()
                        {
                            Status = false,
                            Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
                        }.ToString();
                    }

                    decimal raporkod = 222011411225697M;
                    string procname = "XRPP_SRC_9000";

                    var termparam = db.Select<TerminalParameter>(TerminalParameter.SELECT_SQL)?.FirstOrDefault();
                    if (termparam != null)
                    {
                        if (termparam.report_code > 0) raporkod = termparam.report_code;
                        if (!string.IsNullOrEmpty(termparam.procedure_name)) procname = termparam.procedure_name;
                    }

                    var profile = db.Select<BranchProfileModel>(string.Format(BranchProfileModel.SQL_SELECT, serviceparam.Token.BranchId, serviceparam.Token.Username))?.FirstOrDefault();
                    if (profile == null)
                    {
                        return new ResultObject<string>()
                        {
                            Status = false,
                            Message = $"İş yeri profil tanımı bulunamadı! {serviceparam.Token.Username}"
                        }.ToString();
                    }
                    if (string.IsNullOrWhiteSpace(profile.worder_ac_op3_printer))
                    {
                        return new ResultObject<string>()
                        {
                            Status = false,
                            Message = $"İş yeri profil tanımında `Üretim Safha Takibi` yazıcısı tanımlı değil! {serviceparam.Token.Username}"
                        }.ToString();
                    }

                    string[] parameterField = null;
                    object[] parameterValue = null;
                    if (serviceparam.InfoId > 0 && !string.IsNullOrWhiteSpace(serviceparam.Filter))
                    {
                        parameterField = new string[] { "ppackage", "ppackageid" };
                        parameterValue = new object[] { serviceparam.Filter, serviceparam.InfoId };
                    }
                    else if (serviceparam.InfoId > 0)
                    {
                        parameterField = new string[] { "ppackageid" };
                        parameterValue = new object[] { serviceparam.InfoId };
                    }
                    else if (!string.IsNullOrWhiteSpace(serviceparam.Filter))
                    {
                        parameterField = new string[] { "ppackage" };
                        parameterValue = new object[] { serviceparam.Filter };
                    }
                    else
                    {
                        return new ResultObject<string>()
                        {
                            Status = false,
                            Message = $"Parametre eksik `ppackage` `ppackageid` en az bir parametre gerekli! (XRPP_SRC_9000)"
                        }.ToString();
                    }

                    var res = GetReportServ().SendDirectReport2(profile.worder_ac_op3_printer, serviceparam.Token.UserId, serviceparam.Token.Password, raporkod, procname, parameterField, parameterValue);
                    //var res = GetReportServ().SendDirectReport2(profile.worder_ac_op3_printer, serviceparam.Token.UserId, serviceparam.Token.Password, 222011411225697M, "XRPP_SRC_9000", parameterField, parameterValue);
                    result.Status = string.IsNullOrEmpty(res);
                    result.Message = res;
                }

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<string>()
                {
                    Status = false,
                    Message = exc.Message,
                    Values = exc.StackTrace
                }.ToString();
            }
        }
    }

}