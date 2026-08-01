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
    public class GetReferralOrdersMethod : BaseMethod<Params.SelectParam>
    {
        public GetReferralOrdersMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var result = new ResultObject<List<ReferralInfoModel>>();

                StringBuilder sql = new StringBuilder();
                sql.AppendFormat(@"SELECT ro.referral_orders_m_id,ro.doc_no,ro.entity_id,fe.entity_code,fe.entity_name,TO_CHAR(ro.doc_date, 'DD.MM.YYYY') doc_date,ro.transport_type_id,tt.transport_type_code,tt.description transport_type_desc,
ro.transporter_id,tp.transporter_code,tp.transporter_name,ro.vehicle_id,ve.description vehicle_desc,CASE WHEN ro.license_plate IS NULL THEN ve.license_plate ELSE ro.license_plate END license_plate,
CASE WHEN ro.driver_identify_no IS NULL THEN ve.driver_identify_no ELSE ro.driver_identify_no END driver_identify_no,
CASE WHEN ro.driver_name IS NULL THEN ve.driver_name ELSE ro.driver_name END driver_name,
CASE WHEN ro.driver_family_name IS NULL THEN ve.driver_family_name ELSE ro.driver_family_name END driver_family_name,
CASE WHEN ro.driver_gsm_no IS NULL THEN ve.driver_gsm_no ELSE ro.driver_gsm_no END driver_gsm_no,ro.shipping_desc1,ro.transport_equipment,
ro.shipping_address1,ro.shipping_address2,ro.shipping_address3,ro.request_status 
FROM psmt_referral_orders_m ro LEFT JOIN psmd_vehicle ve ON ro.vehicle_id = ve.vehicle_id LEFT JOIN 
psmd_transport_type tt ON ro.transport_type_id = tt.transport_type_id LEFT JOIN 
psmd_transporter tp ON ro.transporter_id = tp.transporter_id LEFT JOIN find_entity fe ON ro.entity_id = fe.entity_id
WHERE ro.branch_id = {0}
AND ro.is_item_picking = 0 AND ro.referral_order_status = 1
AND ro.referral_orders_m_id IN (SELECT d.referral_orders_m_id FROM psmt_referral_orders_d d WHERE d.whouse_id = {1}) ", serviceparam.Token.BranchId, serviceparam.DepotId);
                if (!string.IsNullOrWhiteSpace(serviceparam.Filter))
                {
                    sql.AppendFormat(" AND (ro.doc_no LIKE '%{0}%' OR fe.entity_code LIKE '%{0}%' OR fe.entity_name LIKE '%{0}%') ", serviceparam.Filter);
                }
                sql.Append(" ORDER BY ro.doc_no,ro.doc_date ");

                using (DataClient db = new DataClient())
                {
                    if (!db.Connect())
                    {
                        return new ResultObject<List<ReferralInfoModel>>()
                        {
                            Status = false,
                            Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
                        }.ToString();
                    }

                    var orders = db.Select<ReferralInfoModel>(sql.ToString());
                    result.Values = orders;
                    result.Status = orders != null && orders.Count > 0;
                }

                //var _SParam = new UTerminalService.ServiceRequestOfSelectParam();
                //_SParam.Token = (UTerminalService.Token)serviceparam.Token;
                //_SParam.Value = new UTerminalService.SelectParam();
                //_SParam.Value.DepotId = serviceparam.DepotId;
                //_SParam.Value.InfoId = serviceparam.InfoId;
                //_SParam.Value.IsItemPicking = 0;
                //_SParam.Value.SearchEntity = serviceparam.Filter;

                //var res = GetUTerminalService().GetReferralOrders(_SParam);

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<ReferralInfoModel>>()
                {
                    Status = false,
                    Message = $"Db sunucusuna bağlanılamadı! {exc.Message}"
                }.ToString();
            }
        }
    }

    public class ReferralInfoModel
    {
        public ReferralInfoModel() { }

        public int referral_orders_m_id { get; set; }
        public string doc_no { get; set; }
        public int entity_id { get; set; }
        public string entity_code { get; set; }
        public string entity_name { get; set; }
        public string doc_date { get; set; }
        public int transport_type_id { get; set; }
        public string transport_type_code { get; set; }
        public string transport_type_desc { get; set; }
        public int transporter_id { get; set; }
        public string transporter_code { get; set; }
        public string transporter_name { get; set; }
        public int vehicle_id { get; set; }
        public string vehicle_desc { get; set; }
        public string license_plate { get; set; }
        public string driver_identify_no { get; set; }
        public string driver_name { get; set; }
        public string driver_family_name { get; set; }
        public string driver_gsm_no { get; set; }
        public string shipping_desc1 { get; set; }
        public string transport_equipment { get; set; }
        public string shipping_address1 { get; set; }
        public string shipping_address2 { get; set; }
        public string shipping_address3 { get; set; }
        public int request_status { get; set; }


	}
}