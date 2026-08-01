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
    public class PackageInfoMethod : BaseMethod<Params.SelectParam>
    {
        public PackageInfoMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<string> jsonObject = new ResultObject<string>();

                using (DataClient db = new DataClient())
                {
                    if (!db.Connect())
                    {
                        return new ResultObject<int>()
                        {
                            Status = false,
                            Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
                        }.ToString();
                    }


                    //jsonObject.Values = db.ExecuteScalar($"SELECT info FROM invv_package_m_inf WHERE package_no = '{serviceparam.SearchEntity}'")?.ToString();
                    jsonObject.Values = db.ExecuteScalar($@"SELECT ""uyumsoft"".""zzf_get_package_m_inf""('{serviceparam.SearchEntity}',{serviceparam.InfoId})")?.ToString();
                    jsonObject.Status = string.IsNullOrWhiteSpace(jsonObject.Values) == false;
                    jsonObject.Message = db.Message;

                }
                return jsonObject.ToString();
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

/*
CREATE VIEW invv_package_m_inf AS
	SELECT '<h3>' || pm.package_no || '</h3><p>denem metin</p>' info, pm.package_no FROM invd_package_m pm 
 */
