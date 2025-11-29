using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using SarcamWebService.Process.Params;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetUsersMethod : BaseMethod<Params.SelectParam>
    {
        public GetUsersMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<List<AppdUser>> jsonObject = new ResultObject<List<AppdUser>>();

                using (DataClient db = new DataClient())
                {
                    if (!db.Connect())
                    {
                        return new ResultObject<List<AppdUser>>()
                        {
                            Status = false,
                            Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
                        }.ToString();
                    }
              
                    jsonObject.Status = true;
                    //jsonObject.Values = db.Select<AppdUser>("SELECT us_id,us_name,us_surname,us_username, us_name || ' ' || us_surname txt FROM users WHERE us_enabled = 1 ORDER BY us_name");
                    jsonObject.Values = db.Select<AppdUser>("SELECT user_id us_id,us_name,us_surname,us_name us_username,us_name || ' ' || us_surname txt FROM qltd_users WHERE zz_is_control_user = 1 ORDER BY us_name");
                }
                return jsonObject.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<AppdUser>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}