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
    public class GetPackageMInfoMethod : BaseMethod<Params.GetPackageMInfoParam>
    {
        public GetPackageMInfoMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                UTerminalService.ServiceResultOfOutPacKageD res = null;

                // Hızlı yol: kullanıcı doğrulanmışsa palet içeriğini ERP'ye gitmeden veritabanından oku.
                var token = serviceparam.Token;
                if (token != null && PackageFastLookup.Enabled && TrustedTokenCache.IsTrusted(token.Username, token.Password))
                {
                    var fast = PalletBomLookup.TryGet(token.BranchId, serviceparam.WhouseId, serviceparam.PackageNo);
                    if (fast != null)
                    {
                        res = new UTerminalService.ServiceResultOfOutPacKageD { Result = true, Value = fast };
                    }
                }

                if (res == null)
                {
                    var _SParam = new UTerminalService.ServiceRequestOfInPacKageM();
                    _SParam.Token = (UTerminalService.Token)serviceparam.Token;
                    _SParam.Value = new UTerminalService.InPacKageM();
                    _SParam.Value.WhouseId = serviceparam.WhouseId;
                    _SParam.Value.PackageNo = serviceparam.PackageNo;
                    _SParam.Value.BomPacKageTraMGetItems = true;//serviceparam.BomPacKageTraMGetItems;
                    _SParam.Value.IsMultiInputOutputCriteria = true;
                    _SParam.Value.MultiInputOutputCriteriaValues = new int[] { 1 /*Giriş*/}; //Sadece Girişler okutulmalı.

                    res = GetUTerminalService().GetPackageMInfo(_SParam);
                    if (res != null && res.Result && token != null) TrustedTokenCache.MarkTrusted(token.Username, token.Password);
                }

                if (res.Result && res.Value != null)
                {
                    List<UTerminalService.OutPacKageDBomItem> bomItems = new List<UTerminalService.OutPacKageDBomItem>();
                    //var ids = res.Value.BomItems.Select(p => p.SourceDId).ToArray();
                    using (var db = new DataClient())
                    {
                        //                        var packageList = db.Select<PackageMSourceDInf>($@"SELECT d.item_id,it.item_code,it.item_name,d.package_id,m.package_no,m.qty package_qty,od.qty order_qty,
                        //op.worder_ac_op_id worder_ac_op_id,wm.source_d_id,m.source_m_id
                        //FROM invd_package_d d INNER JOIN invd_item it ON d.item_id = it.item_id INNER JOIN 
                        //invd_package_m m ON d.package_id = m.package_id LEFT JOIN 
                        //prdt_worder_ac_op op ON m.source_d_id = op.worder_ac_op_id LEFT JOIN 
                        //prdt_worder_m wm ON op.worder_m_id = wm.worder_m_id LEFT JOIN 
                        //psmt_order_d od ON wm.source_d_id = od.order_d_id
                        //WHERE d.package_m_id = {res.Value.PackageMId}
                        //ORDER BY it.item_code");
                        var packageList = db.Select<PackageMSourceDInf>($@"SELECT * FROM zv_invd_package_m WHERE package_m_id = {res.Value.PackageMId} ");
                        if (packageList != null && packageList.Count > 0)
                        {
                            for (int i = 0; i < packageList.Count; i++)
                            {
								UTerminalService.OutPacKageDBomItem packItem = null;
                                if (res.Value != null && res.Value.BomItems != null)
                                    packItem = res.Value.BomItems.FirstOrDefault(x => x.ItemId == packageList[i].item_id);
                                else
                                    packItem = new UTerminalService.OutPacKageDBomItem();
                                if (packItem == null)
                                {
                                    // Önceden burada NullReferenceException oluşuyordu.
                                    throw new Exception($"Ambalaj içeriği eşleşmedi! Ambalaj: {res.Value.PackageNo}, Stok: {packageList[i].item_code}");
                                }
								var bomItem = new UTerminalService.OutPacKageDBomItem();
                                bomItem.ItemId = packItem.ItemId;
                                bomItem.ItemCode = packItem.ItemCode;
                                bomItem.ItemName = packItem.ItemName;
                                bomItem.LotCode = packItem.LotCode;
                                bomItem.LotId = packItem.LotId;
                                bomItem.ColorId = packItem.ColorId;
                                bomItem.ColorCode = packItem.ColorCode;
                                bomItem.QualityId = packItem.QualityId;
                                bomItem.QualityCode = packItem.QualityCode;

                                bomItem.ItemAttribute1Id = packItem.ItemAttribute1Id;
                                bomItem.ItemAttribute1Code = packItem.ItemAttribute1Code;
                                bomItem.ItemAttribute2Id = packItem.ItemAttribute2Id;
                                bomItem.ItemAttribute2Code = packItem.ItemAttribute2Code;
                                bomItem.ItemAttribute3Id = packItem.ItemAttribute3Id;
                                bomItem.ItemAttribute3Code = packItem.ItemAttribute3Code;
                                bomItem.PackageMId = packItem.PackageMId;
                                bomItem.PackageMNo = packItem.PackageMNo;
                                bomItem.PackageTypeId = packItem.PackageTypeId;
                                bomItem.UnitId = packItem.UnitId;
                                bomItem.UnitCode = packItem.UnitCode;
                                bomItem.Qty = packageList[i].package_qty; //packItem.Qty;
                                bomItem.FreePrmMCode = packItem.FreePrmMCode;
                                bomItem.FreePrmMId = packageList[i].source_d_id; //packItem.FreePrmMId;
                                bomItem.QtyFreePrm = packItem.QtyFreePrm;
                                bomItem.SourceDId = packItem.SourceDId;
                                bomItems.Add(bomItem);
                            }
                            res.Value.BomItems = bomItems.ToArray();
                        }

                        //var orderIdList = db.Select<PackageMSourceDInf>($"SELECT m.source_d_id,m.source_m_id,acop.worder_ac_op_id FROM prdt_worder_ac_op acop INNER JOIN prdt_worder_m m ON acop.worder_m_id = m.worder_m_id WHERE acop.worder_ac_op_id IN ({string.Join(",", ids)})");
                        //if (orderIdList != null && orderIdList.Count > 0)
                        //{
                        //    for (int i = 0; i < res.Value.BomItems.Length; i++)
                        //    {
                        //        var index = orderIdList.FindIndex(p => p.worder_ac_op_id == res.Value.BomItems[i].SourceDId);
                        //        if (index >= 0)
                        //        {
                        //            res.Value.BomItems[i].FreePrmMId = orderIdList[index].source_d_id;
                        //        }
                        //    }
                        //}
                    }
                }

                var result = new ResultObject<UTerminalService.OutPacKageD>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = res.Value;

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<UTerminalService.OutPacKageD>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }

    class PackageMSourceDInf
    {
        public PackageMSourceDInf() { }

        public int item_id { get; set; }
        public string item_code { get; set; }
        public string item_name { get; set; }
        public int package_id { get; set; }
        public string package_no { get; set; }
        public decimal package_qty { get; set; }
        public decimal order_qty { get; set; }
        public int source_d_id { get; set; }
        public int source_m_id { get; set; }
        public int worder_ac_op_id { get; set; }
    }
}