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
    public class ClosePackageCycleCountMethod : BaseMethod<Params.SelectParam>
    {
        public ClosePackageCycleCountMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<bool> jsonObject = new ResultObject<bool>();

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

                    var ids = db.Count($@"INSERT INTO invt_package_cycle_count_m (create_user_id,create_date,co_id,branch_id,doc_date,doc_no,whouse_id,is_count_with_location,note1)
SELECT create_user_id,create_date,co_id,branch_id,doc_date,doc_no,whouse_id,is_count_with_location,note1 FROM zz_package_cycle_count_m WHERE package_cycle_count_m_id = {serviceparam.InfoId} 
RETURNING package_cycle_count_m_id");

                    if (ids > 0)
                    {
                        db.Execute($@"INSERT INTO invt_package_cycle_count_d (create_user_id,create_date,package_cycle_count_m_id,co_id,branch_id,package_no,bwh_location_id)
SELECT create_user_id,create_date,{ids},co_id,branch_id,package_no,bwh_location_id 
FROM zz_package_cycle_count_d WHERE package_cycle_count_m_id = {serviceparam.InfoId}");
                    }

                    jsonObject.Status = db.Execute($"UPDATE zz_package_cycle_count_m SET is_closed = 1 WHERE package_cycle_count_m_id = {serviceparam.InfoId} ");
                    jsonObject.Message = db.Message;
                }
                return jsonObject.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<bool>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}