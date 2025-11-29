using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class PackageMSetNumuneMethod : BaseMethod<Params.SelectParam>
    {
        public PackageMSetNumuneMethod(HttpContext context) : base(context) { }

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

                    var package = db.FillTable($@"SELECT * from ""uyumsoft"".""zz_sp_quality_control_set""({serviceparam.Token.UserId},'{serviceparam.SearchEntity}',{serviceparam.InfoId})");
                    if (package != null && package.Rows.Count > 0)
                    {
                        int id = 0;
                        int.TryParse(package.Rows[0][0].ToString(), out id);
                        result.Status = id > 0;
                        result.Message = package.Rows[0][1].ToString();
                        result.RowCount = id;
                    }
                    else
                    {
                        result.Status = false;
                        result.Message = "Server hatası " + db.Message;
                        result.RowCount = 0;
                    }

                    //if (db.Execute(string.Format("UPDATE invd_package_m SET zz_knumune = 1,update_date = CURRENT_TIMESTAMP, update_user_id = {0} WHERE package_no = '{1}'", serviceparam.Token.UserId, serviceparam.SearchEntity)))
                    //{
                    //    result.Status = true;
                    //    db.Execute(string.Format("UPDATE qltt_lqc_master SET zz_knumune = 1, update_date = CURRENT_TIMESTAMP,update_user_id = {0} WHERE lqc_no = '{1}'", serviceparam.Token.UserId, serviceparam.SearchEntity));

                    //    db.Execute($"INSERT INTO \"uyumsoft\".\"zzzt_zz_quality_control\" (create_user_id,create_date,user_id,doc_date,package_m_id,control_type) VALUES ({serviceparam.Token.UserId},CURRENT_TIMESTAMP,{serviceparam.Token.UserId},CURRENT_DATE,1031,1) RETURNING quality_control_id");
                    
                    //}
                    //else
                    //{
                    //    result.Message = db.Message;
                    //    result.Status = false;
                    //}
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