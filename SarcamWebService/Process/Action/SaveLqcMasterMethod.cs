using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Models;
using SarcamWebService.Process.Objects;
using SarcamWebService.UyumWebServ;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class SaveLqcMasterMethod : BaseMethod<Params.SaveLqcMasterParam>
    {
        public SaveLqcMasterMethod(HttpContext context) : base(context) { }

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

                LqcMaster master = new LqcMaster();
                master.Id = serviceparam.Master.id;
                master.CoId = serviceparam.Token.CoId;
                master.CoCode = serviceparam.Token.CoCode;
                master.BranchId = serviceparam.Token.BranchId;
                master.BranchCode = serviceparam.Token.BranchCode;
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
                master.UseMan2 = serviceparam.Master.use_man2;
                master.OpenClose = ActionState.Açık;
                master.BomMId = serviceparam.Master.bom_m_id;

                List<LqcDetail> details = new List<LqcDetail>();
                for (int i = 0; i < serviceparam.Details.Count; i++)
                {
                    LqcDetail detail = new LqcDetail();
                    detail.Id = serviceparam.Details[i].lqc_d_id;
                    detail.ControlGroupId = serviceparam.Details[i].control_group_id;

                    detail.UpdateUserId = serviceparam.Token.UserId;
                    detail.UpdateDate = DateTime.Now;

                    detail.DocId = serviceparam.Details[i].doc_id;
                    detail.DocRevNo = serviceparam.Details[i].doc_rev_no;
                    detail.EquipmentId = serviceparam.Details[i].equipment_id;
                    detail.PointType = serviceparam.Details[i].point_type == 1 ? PointType.Nitel : PointType.Nicel;
                    detail.ControlPointId = serviceparam.Details[i].control_point_id;
                    detail.LqcMasterId = serviceparam.Details[i].lqc_master_id;

                    //detail.PointResult = serviceparam.Details[i].point_result;
                    //detail.SampleNo = serviceparam.Details[i].sample_no;

                    detail.PointQty = serviceparam.Details[i].point_qty;
                    detail.UnitId = serviceparam.Details[i].unit_id;
                    //detail.UnitCode = serviceparam.Details[i].unit_code;

                    detail.MaxPointQty = serviceparam.Details[i].max_point_qty;
                    detail.MaxPointTqty = serviceparam.Details[i].max_point_tqty;

                    detail.MinPointQty = serviceparam.Details[i].min_point_qty;
                    detail.MinPointTqty = serviceparam.Details[i].min_point_tqty;

                    detail.NominalPointQty = serviceparam.Details[i].nominal_point_qty;
                    detail.UtoleranceQty = serviceparam.Details[i].utolerance_qty;
                    detail.DtoleranceQty = serviceparam.Details[i].dtolerance_qty;

                    detail.PointDetailId = serviceparam.Details[i].point_detail_id;
                    detail.PointDetailId2 = serviceparam.Details[i].point_detail_id2;

                    detail.LineNo = serviceparam.Details[i].line_no;

                    if (serviceparam.Details[i].point_type == 1)
                    {
                        if (serviceparam.Details[i].point_detail_id == serviceparam.Details[i].point_detail_id2)
                        {
                            detail.PointResult = 1;
                            detail.Sample = "Evet";
                        }
                        else
                        {
                            detail.PointResult = 2;
                            detail.Sample = "Hayır";
                        }
                    }
                    else
                    {
                        //if (detail.PointQty > (detail.MinPointQty - detail.DtoleranceQty) && detail.PointQty < (detail.MaxPointQty + detail.UtoleranceQty))
                        if (detail.PointQty > detail.MinPointQty && detail.PointQty < detail.MaxPointQty)
                        {
                            detail.PointResult = 1;
                            detail.Sample = "Evet";
                        }
                        else
                        {
                            detail.PointResult = 2;
                            detail.Sample = "Hayır";
                        }
                    }

                    detail.Modified = 1;

                    details.Add(detail);
                }
                master.UyumDetailItem = details.ToArray();

                UyumServiceRequestOfString Context = new UyumServiceRequestOfString();
                Context.Token = (UyumToken)serviceparam.Token;
                Context.Value = XmlHelper.ToXml(master);

                var res = GetUyumWebServ().SaveUyumObjectFromXML(Context);
                if (res != null)
                {
                    if (res.Success)
                    {
                        LqcMasterResult master2 = (LqcMasterResult)XmlHelper.FromXml(res.Value, typeof(LqcMasterResult));
                        if (master2 != null) result.Values = master2.Id;

                        #region Sonuc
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

                            SaveImage(db, serviceparam);

                            var terminalparam = db.Select<TerminalParameter>(TerminalParameter.SELECT_SQL)?.FirstOrDefault();
                            if (terminalparam == null)
                            {
                                return new ResultObject<List<MasterQM>>()
                                {
                                    Status = false,
                                    Message = $"Terminal parametresi tanımlı değil! {db.Message}"
                                }.ToString();
                            }

                            //string reasonCode = "SON KABUL";
                            //if (serviceparam.ResultType == 1)
                            //    reasonCode = "SON KABUL";
                            //else if (serviceparam.ResultType == 2)
                            //    reasonCode = "SON RED";
                            //else
                            //    reasonCode = "SON ŞARTLI KABUL";

                            //var ar_reason_id_obj = db.ExecuteScalar(string.Format(@"SELECT ar_reason_id FROM qltd_ar_reasons WHERE ar_reason_code = '{0}' LIMIT 1", reasonCode));
                            //if (ar_reason_id_obj != null && ar_reason_id_obj != DBNull.Value) ar_reason_id = Convert.ToInt32(ar_reason_id_obj);

                            if (terminalparam.ar_reason_id == 0 || terminalparam.ar_reason_id1 == 0 || terminalparam.ar_reason_id2 == 0)
                            {
                                return new ResultObject<List<MasterQM>>()
                                {
                                    Status = false,
                                    Message = $"Terminal parametresi Onay/Red Durumu tanımı bulunamadı! (SON KABUL/SON RED)"
                                }.ToString();
                            }

                            LqcResult resMaster = new LqcResult();
                            resMaster.LqcMasterId = serviceparam.Master.id;
                            resMaster.CoId = serviceparam.Token.CoId;
                            resMaster.BranchId = serviceparam.Token.BranchId;
                            resMaster.ControlUserId = serviceparam.Master.control_user_id;
                            resMaster.Name = serviceparam.Master.us_name;
                            resMaster.Surname = serviceparam.Master.us_surname;
                            resMaster.MeasurementOk = true;
                            //resMaster.CreateDate = DateTime.Now;
                            //resMaster.Description4 = serviceparam.Master.description4;
                            resMaster.LqcDate = DateTime.Now.Date;
                            resMaster.ControlQty = serviceparam.Master.control_qty;
                            resMaster.ControlType = ControlType.SıkıKontrol;
                            resMaster.ControlUserId = serviceparam.Master.control_user_id;
                            resMaster.DocNo = serviceparam.Master.doc_no;
                            resMaster.Humidity = 0;
                            resMaster.ItemId = serviceparam.Master.item_id;
                            resMaster.ItemCode = serviceparam.Master.item_code;
                            resMaster.LqcNo = serviceparam.Master.lqc_no;
                            resMaster.LqcSource = LqcSource.Üretim;
                            resMaster.UnitId = serviceparam.Master.unit_id;
                            resMaster.UnitCode = serviceparam.Master.unit_code;
                            resMaster.Name = serviceparam.Master.us_name;
                            resMaster.Surname = serviceparam.Master.us_surname;
                            resMaster.OpenClose = ActionState.Açık;
                            resMaster.BomMId = serviceparam.Master.bom_m_id;

                            //resMaster.ArReasonId = ar_reason_id;,
                            if (serviceparam.ResultType == 1)
                                resMaster.ArReasonId = terminalparam.ar_reason_id;
                            else if (serviceparam.ResultType == 2)
                                resMaster.ArReasonId = terminalparam.ar_reason_id1;
                            else
                                resMaster.ArReasonId = terminalparam.ar_reason_id2;

                            UyumServiceRequestOfString Context3 = new UyumServiceRequestOfString();
                            Context3.Token = (UyumToken)serviceparam.Token;
                            Context3.Value = XmlHelper.ToXml(resMaster);

                            var res3 = GetUyumWebServ().SaveUyumObjectFromXML(Context3);
                            if (res3 != null)
                            {
                                if (res3.Success)
                                {
                                    LqcResultResponse master3 = (LqcResultResponse)XmlHelper.FromXml(res3.Value, typeof(LqcResultResponse));
                                    if (master3 != null) result.Values = master3.Id;

                                    db.Execute(string.Format("UPDATE QLTT_LQC_RESULT set description4 = '{1}' WHERE lqc_result_id = {0}", master3.Id, serviceparam.Master.description4.Replace("'","`")));

                                    //int zz_status = 11;
                                    //if (serviceparam.ResultType == 1)
                                    //    zz_status = 11;
                                    //else if (serviceparam.ResultType == 2)
                                    //    zz_status = 13;
                                    //else
                                    //    zz_status = 12;

                                    //int packageId = 0;
                                    //string whereforupdate = "";
                                    //if (serviceparam.Master.package_id > 0)
                                    //    whereforupdate = $" WHERE package_id = {serviceparam.Master.package_id}";
                                    //else
                                    //    whereforupdate = $" WHERE package_no = {serviceparam.Master.doc_no}";

                                    //string sql = $@"UPDATE invd_package_m SET zz_kstatus = '{zz_status}', update_date = CURRENT_TIMESTAMP, update_user_id = {serviceparam.Token.UserId} {whereforupdate} RETURNING package_id";

                                    //Logger.WriteFileLog(new StringBuilder().Append("ambalaj update:").Append(sql).ToString());

                                    //var packageobj = db.ExecuteScalar(sql);

                                    //if (packageobj != null)
                                    //{
                                    //    packageId = Convert.ToInt32(packageobj);
                                    //}
                                    //if (packageId > 0)
                                    //    db.Execute($"INSERT INTO QLTT_LQC_RESULT_PACKAGE (create_user_id,create_date,package_m_id,lqc_result_id) VALUES ({serviceparam.Token.UserId},CURRENT_TIMESTAMP,{packageId},{master3.Id})");
                                }
                                result.Status = res3.Success;
                                result.Message = res3.Message;
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        result.Status = false;
                        result.Message = res.Message;
                    }
                }
                else
                {
                    result.Status = false;
                    result.Message = "Sunucu yanıt vermedi (278)";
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

        private void SaveImage(DataClient db, Params.SaveLqcMasterParam param)
        {
            try
            {
                string fileUploadDir = @"C:\inetpub\wwwroot\Senfoni\FileUploads";
                if (System.Configuration.ConfigurationManager.AppSettings["FileUploadDir"] != null)
                {
                    fileUploadDir = System.Configuration.ConfigurationManager.AppSettings["FileUploadDir"].ToString();
                }

                if (param.Files != null && param.Files.Count > 0)
                {
                    for (int i = 0; i < param.Files.Count; i++)
                    {
                        string filename = string.Concat(Guid.NewGuid().ToString("N"), ".png");

                        byte[] tempBytes = Convert.FromBase64String(param.Files[i]);
                        File.WriteAllBytes(string.Format(@"{1}\{0}", filename, fileUploadDir), tempBytes);

                        db.Execute($"INSERT INTO gnld_upload_file (create_date,create_user_id,description,long_file_name,relation_id,relation_object,sh0rt_file_name,document_type,attach_doc_type_id) VALUES (CURRENT_TIMESTAMP,{serviceparam.Token.UserId},'Kalite kontrol','{filename}',{serviceparam.Master.id},-647076086,'{filename}',1,0)");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.E(ex);
            }
        }
    }
}