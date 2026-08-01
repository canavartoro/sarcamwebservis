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
    public class GetMasterQMMethod : BaseMethod<Params.SelectParam>
    {
        public GetMasterQMMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<List<MasterQM>> jsonObject = new ResultObject<List<MasterQM>>();

                using (DataClient db = new DataClient())
                {
                    if (!db.Connect())
                    {
                        return new ResultObject<List<MasterQM>>()
                        {
                            Status = false,
                            Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
                        }.ToString();
                    }

                    StringBuilder sql = new StringBuilder();
                    sql.AppendFormat(@"SELECT qm.id,qm.lqc_no,qm.doc_no,qm.package_id,pk.package_no package_no2,TO_CHAR(qm.lqc_date, 'DD.MM.YYYY') lqc_date,qm.bom_m_id,
qm.item_id,it.item_code,it.item_name,qm.unit_id,un.unit_code,qm.control_qty,qm.control_user_id,us.us_name,us.us_surname,us.us_username,qm.description4,qm.use_man2,
(SELECT px.package_no FROM invd_package_m px WHERE px.source_d_id > 0 AND px.source_d_id = qm.source_d_id ORDER BY px.package_id ASC LIMIT 1) package_no,pk.worder_m_id 
FROM QLTT_LQC_MASTER qm LEFT JOIN invd_item it ON qm.item_id = it.item_id LEFT JOIN 
users us ON qm.control_user_id = us.us_id LEFT JOIN invd_unit un ON qm.unit_id = un.unit_id LEFT JOIN invd_package_m pk ON qm.package_id = pk.package_id
WHERE qm.""measurement_ok"" = {1}  AND QM.branch_id = {0} ", serviceparam.Token.BranchId, serviceparam.GetBaseInfo ? "1" : "0");
                    if (!string.IsNullOrWhiteSpace(serviceparam.Filter))
                    {
                        sql.AppendFormat(" AND (qm.lqc_no LIKE '%{0}%' OR it.item_code LIKE '%{0}%' OR it.item_name LIKE '%{0}%') ", serviceparam.Filter);
                    }
                    else
                    {
                        sql.AppendFormat(" AND (qm.lqc_date >= '{0}' AND qm.lqc_date <= '{1}'::date) ", serviceparam.SearchDate.ToString("yyyy-MM-dd HH:mm:ss"),serviceparam.SearchEntity);
                    }
                    sql.Append(" ORDER BY qm.create_date DESC, qm.item_id ");                    

                    jsonObject.Status = true;
                    jsonObject.Values = db.Select<MasterQM>(sql.ToString());
                    if(!(jsonObject.Values != null && jsonObject.Values.Count > 0))
                    {
                        Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(sql.ToString()).ToString());
                    }
                }
                return jsonObject.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<MasterQM>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}