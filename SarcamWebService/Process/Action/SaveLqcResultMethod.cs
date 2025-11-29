using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Models;
using SarcamWebService.Process.Objects;
using SarcamWebService.UyumWebServ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class SaveLqcResultMethod : BaseMethod<Params.SaveLqcMasterParam>
    {
        public SaveLqcResultMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<int>();
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                int ar_reason_id = 0; 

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


                    var ar_reason_id_obj = db.ExecuteScalar(string.Format(@"SELECT ar_reason_id FROM qltd_ar_reasons WHERE ar_reason_code = '{0}' LIMIT 1", serviceparam.Result == 1 ? "SON KABUL" : "SON RED"));
                    if (ar_reason_id_obj != null && ar_reason_id_obj != DBNull.Value) ar_reason_id = Convert.ToInt32(ar_reason_id_obj);
                }

                if (ar_reason_id == 0)
                {
                    return new ResultObject<List<MasterQM>>()
                    {
                        Status = false,
                        Message = $"Onay/Red Durumu tanımı bulunamadı! (SON KABUL/SON RED)"
                    }.ToString();
                }

                LqcResult master = new LqcResult();
                master.LqcMasterId = serviceparam.Master.id;
                master.CoId = serviceparam.Token.CoId;
                master.BranchId = serviceparam.Token.BranchId;
                master.ControlUserId = serviceparam.Master.control_user_id;
                master.Name = serviceparam.Master.us_name;
                master.Surname = serviceparam.Master.us_surname;
                master.MeasurementOk = true;
                //master.CreateDate = DateTime.Now;
                master.Description4 = serviceparam.Master.description4;
                master.LqcDate = DateTime.Now.Date;
                master.ControlQty = serviceparam.Master.control_qty;
                master.ControlType = ControlType.SıkıKontrol;
                master.ControlUserId = serviceparam.Master.control_user_id;
                master.DocNo = serviceparam.Master.doc_no;
                master.Humidity = 0;
                master.ItemId = serviceparam.Master.item_id;
                master.ItemCode = serviceparam.Master.item_code;
                master.LqcNo = serviceparam.Master.lqc_no;
                master.LqcSource = LqcSource.Üretim;
                master.UnitId = serviceparam.Master.unit_id;
                master.UnitCode = serviceparam.Master.unit_code;
                master.Name = serviceparam.Master.us_name;
                master.Surname = serviceparam.Master.us_surname;
                master.OpenClose = ActionState.Açık;
                master.BomMId = serviceparam.Master.bom_m_id;

                master.ArReasonId = ar_reason_id;

                UyumServiceRequestOfString Context = new UyumServiceRequestOfString();
                Context.Token = (UyumToken)serviceparam.Token;
                Context.Value = XmlHelper.ToXml(master);

                var res = GetUyumWebServ().SaveUyumObjectFromXML(Context);
                if (res != null)
                {
                    if (res.Success)
                    {
                        LqcResultResponse master2 = (LqcResultResponse)XmlHelper.FromXml(res.Value, typeof(LqcResultResponse));
                        if (master2 != null) result.Values = master2.Id;

                    }
                    result.Status = res.Success;
                    result.Message = res.Message;
                }

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<int>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}