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
    public class GetLQCDetailMethod : BaseMethod<Params.SelectParam>
    {
        public GetLQCDetailMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                ResultObject<List<MasterQD>> jsonObject = new ResultObject<List<MasterQD>>();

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

                    jsonObject.Status = true;
                    //                    jsonObject.Values = db.Select<MasterQD>($@"SELECT ld.lqc_master_id,lq.id,ld.lqc_d_id,ld.control_point_id,qp.control_point_code,qp.control_point_desc,
                    //qp.point_type,CASE qp.point_type WHEN 1 THEN 'Nitel' WHEN 2 THEN 'Nicel' ELSE '?' END point_type_desc,
                    //un.unit_code,ld.max_point_qty,ld.point_qty,ld.min_point_qty,ld.point_result,ld.sample,ld.sample_no,ld.line_no 
                    //FROM qltt_lqc_master lq LEFT JOIN qltt_lqc_d ld ON lq.id = ld.lqc_master_id LEFT JOIN 
                    //qltd_control_points qp ON ld.control_point_id = qp.control_point_id LEFT JOIN invd_unit un ON ld.unit_id = un.unit_id
                    //WHERE ld.lqc_master_id = {serviceparam.InfoId}
                    //ORDER BY ld.line_no");

                    jsonObject.Values = db.Select<MasterQD>($@"SELECT ld.lqc_master_id,lq.id,ld.doc_id,ld.control_group_id,ld.lqc_d_id,ld.control_point_id,qp.control_point_code,qp.control_point_desc,
qp.point_type,CASE qp.point_type WHEN 1 THEN 'Nitel' WHEN 2 THEN 'Nicel' ELSE '?' END point_type_desc,ld.doc_rev_no,ld.equipment_id,ld.lqc_master_id,ld.point_detail_id,ld.utolerance_qty,ld.point_detail_id2,
un.unit_code,un.unit_id,ld.max_point_qty,ld.point_qty,ld.min_point_qty,ld.point_result,ld.sample,ld.sample_no,ld.line_no,ld.max_point_tqty,ld.min_point_tqty,ld.nominal_point_qty,ld.dtolerance_qty,
ARRAY_AGG(ROW_TO_JSON(pdt)) nitel_deger
FROM qltt_lqc_master lq LEFT JOIN qltt_lqc_d ld ON lq.id = ld.lqc_master_id LEFT JOIN 
qltd_control_points qp ON ld.control_point_id = qp.control_point_id LEFT JOIN invd_unit un ON ld.unit_id = un.unit_id LEFT JOIN
(SELECT pd.point_detail_id,pd.point_detail_code,pd.control_point_id FROM qltd_point_detail pd) pdt ON ld.control_point_id = pdt.control_point_id
WHERE ld.lqc_master_id = {serviceparam.InfoId}
GROUP BY ld.lqc_master_id,lq.id,ld.control_group_id,ld.lqc_d_id,ld.doc_id,ld.control_point_id,qp.control_point_code,ld.point_detail_id,ld.utolerance_qty,ld.point_detail_id2,
ld.doc_rev_no,qp.control_point_desc,qp.point_type,ld.equipment_id,ld.lqc_master_id,ld.max_point_tqty,ld.min_point_tqty,ld.nominal_point_qty,ld.dtolerance_qty,
un.unit_code,un.unit_id,ld.max_point_qty,ld.point_qty,ld.min_point_qty,ld.point_result,ld.sample,ld.sample_no,ld.line_no
ORDER BY ld.control_point_id,ld.line_no");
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