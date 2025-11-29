using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using SarcamWebService.Data;
using SarcamWebService.Models;
using SarcamWebService.Process.Action;
using SarcamWebService.Process.Objects;
using SarcamWebService.SarcamUvtService;

namespace SarcamWebService.Helpers
{
    public class PackageHelper
    {
        public const int AMBALAJ_TRANSFER = 3;
        public const int AMBALAJ_SAYIM = 4;
        public const int AMBALAJ_COZ = 5;
        public const int AMBALAJ_BUL = 6;
        public const int AMBALAJLARI_AL = 7;
        public const int COZ_DEPO = 8;
        public const int AMBALAJ_OLUSTUR = 9;
        public const int PALET_OLUSTUR = 10;

        protected ReportServ.ReportWebService reportWebService = null;

        public ReportServ.ReportWebService GetReportServ()
        {
            if (reportWebService == null)
            {
                reportWebService = new ReportServ.ReportWebService();
                string url = global::SarcamWebService.Properties.Settings.Default.ReportUrl;
                if (string.IsNullOrWhiteSpace(url)) url = @"http://oratest.ofis.uyumcloud.com/WriteWebService/ReportWebService.asmx";
                if (!url.ToLower().Contains("reportwebservice"))
                {
                    if (url.EndsWith("/")) url = string.Concat(url, "WriteWebService/ReportWebService.asmx");
                    else
                        url = string.Concat(url, "/WriteWebService/ReportWebService.asmx");
                }
                reportWebService.Url = url;
                reportWebService.Timeout = 999999;
            }
            return reportWebService;
        }

        protected UyumWebServ.UyumWebService uyumWebServ = null;
        public UyumWebServ.UyumWebService GetUyumWebServ()
        {
            if (uyumWebServ == null)
            {
                uyumWebServ = new UyumWebServ.UyumWebService();
                string url = global::SarcamWebService.Properties.Settings.Default.UyumUrl;
                if (string.IsNullOrWhiteSpace(url)) url = @"http://pgtest.ofis.uyumcloud.com/WebService/UyumWebService.asmx";
                if (!url.ToLower().Contains("uyumwebservice"))
                {
                    if (url.EndsWith("/")) url = string.Concat(url, "WebService/UyumWebService.asmx");
                    else
                        url = string.Concat(url, "/WebService/UyumWebService.asmx");
                }
                uyumWebServ.Url = url;
                uyumWebServ.Timeout = 999999;
            }
            return uyumWebServ;
        }

        protected SarcamUvtService.SarcamUvtWebService sarcamUvtService = null;
        public SarcamUvtService.SarcamUvtWebService GetSarcamUvtService()
        {
            if (sarcamUvtService == null)
            {
                sarcamUvtService = new SarcamUvtService.SarcamUvtWebService();
                string url = global::SarcamWebService.Properties.Settings.Default.UyumUrl;
                if (string.IsNullOrWhiteSpace(url)) url = @"http://localhost:7727/customPrg/sarcamUvtWebService.asmx";
                if (!url.ToLower().Contains("sarcamuvtwebservice"))
                {
                    if (url.EndsWith("/")) url = string.Concat(url, "customPrg/sarcamUvtWebService.asmx");
                    else
                        url = string.Concat(url, "/customPrg/sarcamUvtWebService.asmx");
                }
                sarcamUvtService.Url = url;
                sarcamUvtService.Timeout = 999999;
            }
            return sarcamUvtService;
        }


        UTerminalService.UTerminalServices utermserv = null;
        public PackageHelper(UTerminalService.UTerminalServices utermservice)
        {
            this.utermserv = utermservice;
        }

        public ServiceResult<List<PackageDetailModel>> GetPackageInfo(string userName, string password, int whouseId, string packageNo)
        {
            ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            List<PackageDetailModel> resp = null;
            UTerminalService.ServiceRequestOfItemPickingParam param = new UTerminalService.ServiceRequestOfItemPickingParam();
            param.Token = new UTerminalService.Token();
            param.Token.UserName = userName;
            param.Token.Password = password;
            param.Value = new UTerminalService.ItemPickingParam();
            param.Value.PackageNo = packageNo;
            param.Value.WhouseId = whouseId;

            UTerminalService.ServiceResultOfPackageDetail result = utermserv.GetPackageInfo(param);
            if (result != null)
            {
                //Logger.WriteFileLog(new StringBuilder().Append("Ambalaj bilgisi:").Append("Detay:").Append(Logger.ToXml(result)).ToString());
                res.Success = result.Result;
                if (result.Result)
                {
                    resp = new List<PackageDetailModel>();
                    PackageDetailModel packageInf = new PackageDetailModel();
                    packageInf.PackageNo = result.Value.PackageNo;
                    packageInf.PackageMId = result.Value.PackageDId;
                    packageInf.PackageDId = result.Value.PackageDId;
                    packageInf.Qty = result.Value.Qty;
                    packageInf.UnitId = result.Value.UnitId;
                    packageInf.LotId = result.Value.LotId;
                    //packageInf.LotCode = result.Value.LotCode;
                    packageInf.ColorId = result.Value.ColorId;
                    packageInf.ColorCode = result.Value.ColorCode;
                    packageInf.QualityId = result.Value.QualityId;
                    packageInf.QualityCode = result.Value.QualityCode;
                    packageInf.ItemAttribute1Id = result.Value.ItemAttribute1;
                    packageInf.ItemAttribute1Code = result.Value.ItemAttribute1Code;
                    packageInf.ItemAttribute2Id = result.Value.ItemAttribute2;
                    packageInf.ItemAttribute2Code = result.Value.ItemAttribute2Code;
                    packageInf.ItemAttribute3Id = result.Value.ItemAttribute3;
                    packageInf.ItemAttribute3Code = result.Value.ItemAttribute3Code;
                    if (result.Value.ItemInfo != null)
                    {
                        packageInf.ItemId = result.Value.ItemInfo.Id;
                    }
                    resp.Add(packageInf);
                }
                res.ErrorMessage = result.Message;
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            res.Result = resp;
            return res;
        }

        public ServiceResult<List<PackageDetailModel>> CreatePackageTraMTransfer(UserInfo token, int whouseId, int whouse2Id, DateTime docDate, string docNo, List<PackageDetailModel> packageList, bool print = false)
        {
            ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            UTerminalService.ServiceRequestOfInPacKageTraM param = new UTerminalService.ServiceRequestOfInPacKageTraM();
            param.Token = new UTerminalService.Token();
            param.Token.UserName = token.Username;
            param.Token.Password = token.Password;
            param.Token.BranchId = token.BranchId;
            param.Token.CoId = token.CoId;
            param.Value = new UTerminalService.InPacKageTraM();
            param.Value.DepotId = whouseId;
            param.Value.Depo2Id = whouse2Id;
            param.Value.DocDate = docDate.Date;
            param.Value.DocNo = docNo;
            List<UTerminalService.InPacKageD> packageDList = new List<UTerminalService.InPacKageD>();
            for (int i = 0; i < packageList.Count; i++)
            {
                UTerminalService.InPacKageD inpackageD = new UTerminalService.InPacKageD();
                inpackageD.LineNo = (i + 1) * 10;
                inpackageD.LotId = packageList[i].LotId;
                inpackageD.ItemId = packageList[i].ItemId;
                inpackageD.PackageMId = packageList[i].PackageMId;
                inpackageD.PackageDetailType = 1;
                inpackageD.PackageMNo = packageList[i].PackageNo;
                inpackageD.Qty = packageList[i].Qty;
                inpackageD.UnitId = packageList[i].UnitId;
                inpackageD.MoreInfo = new UTerminalService.InPacKageD_MoreInfo();
                inpackageD.MoreInfo.IsSetLocationFromCode = true;
                inpackageD.MoreInfo.SetLocationCode = packageList[i].EntityName;
                packageDList.Add(inpackageD);
            }
            param.Value.PacKageDList = packageDList.ToArray();
            UTerminalService.ServiceResultOfPackageInfo response = utermserv.CreatePackageTraMTransfer(param);
            if (response != null)
            {
                res.Success = response.Result;
                res.ErrorMessage = response.Message;

                if (response.Result && print)
                {
                    using (DataClient db = new DataClient())
                    {
                        if (!db.Connect())
                        {
                            res.Success = false;
                            res.ErrorMessage = $"Db sunucusuna bağlanılamadı! {db.Message}";
                        }
                        else
                        {
                            decimal raporkod = 119020716305259M;
                            string procname = "RPP_INV_4025";

                            var termparam = db.Select<TerminalParameter>(TerminalParameter.SELECT_SQL)?.FirstOrDefault();
                            if (termparam != null)
                            {
                                if (termparam.report_code2 > 0) raporkod = termparam.report_code2;
                                if (!string.IsNullOrEmpty(termparam.procedure_name2)) procname = termparam.procedure_name2;
                            }

                            var profile = db.Select<BranchProfileModel>(string.Format(BranchProfileModel.SQL_SELECT, token.BranchId, token.Username))?.FirstOrDefault();
                            if (profile == null || string.IsNullOrWhiteSpace(profile.worder_ac_op3_printer))
                            {
                                res.Success = false;
                                res.ErrorMessage = $"İş yeri profil tanımı hatalı! `Üretim Safha Takibi` yazıcısı tanımlı değil! {token.Username}";
                            }
                            else
                            {
                                var pitemmid = db.Count($@"SELECT item_m_id FROM invt_item_m WHERE source_m_id = {response.Value.PackageTraMId}");


                                string[] parameterField = new string[] { "pitemmid" };
                                object[] parameterValue = new object[] { pitemmid };

                                var resstr = GetReportServ().SendDirectReport2(profile.worder_ac_op3_printer, token.UserId, token.Password, raporkod, procname, parameterField, parameterValue);
                                //var resstr = GetReportServ().SendDirectReport2(profile.worder_ac_op3_printer, token.UserId, token.Password, 119020716305259M, "RPP_INV_4025", parameterField, parameterValue);
                                //var resstr = GetReportServ().SendDirectReport2(profile.worder_ac_op3_printer, token.UserId, token.Password, 119072414001239M, "RPP_INV_4025", parameterField, parameterValue);
                                res.Success = string.IsNullOrEmpty(resstr);
                                res.ErrorMessage = resstr;
                            }
                        }

                    }
                }
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            res.Result = new List<PackageDetailModel>();
            return res;
        }

        public ServiceResult<List<PackageDetailModel>> CreatePackageTraM(UserInfo token, int whouseId, int whouse2Id, DateTime docDate, string docNo, PackageDetailModel packageM, List<PackageDetailModel> packageList)
        {
            ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            UTerminalService.ServiceRequestOfInPacKageTraM param = new UTerminalService.ServiceRequestOfInPacKageTraM();
            param.Token = new UTerminalService.Token();
            param.Token.UserName = token.Username;
            param.Token.Password = token.Password;
            param.Token.BranchId = token.BranchId;
            param.Token.CoId = token.CoId;
            param.Value = new UTerminalService.InPacKageTraM();
            param.Value.DepotId = whouseId;
            param.Value.Depo2Id = whouse2Id;
            param.Value.DocDate = docDate.Date;
            param.Value.DocNo = docNo;
            param.Value.IsDocNoCreateAuto = true;
            param.Value.Note1 = packageM.Note;

            InPacKageTraM_MoreInfo pacKageTraMMoreInfo = new InPacKageTraM_MoreInfo();
            pacKageTraMMoreInfo.ColorId = packageM.ColorId;
            pacKageTraMMoreInfo.ItemAttribute1Id = packageM.ItemAttribute1Id;
            pacKageTraMMoreInfo.ItemAttribute2Id = packageM.ItemAttribute2Id;
            pacKageTraMMoreInfo.ItemAttribute3Id = packageM.ItemAttribute3Id;
            pacKageTraMMoreInfo.LotId = packageM.LotId;
            pacKageTraMMoreInfo.ItemId = packageM.ItemId;
            pacKageTraMMoreInfo.PackageTypeId = packageM.PackageTypeId;
            pacKageTraMMoreInfo.QualityId = packageM.QualityId;

            pacKageTraMMoreInfo.SetOperationType = true;
            pacKageTraMMoreInfo.PackageOperationType = 2; // Palet
            pacKageTraMMoreInfo.IsNotTransfer = true;
            pacKageTraMMoreInfo.ReadDocTraIdType = 2; //Ambalaj Giriş


            List<UTerminalService.InPacKageD> packageDList = new List<UTerminalService.InPacKageD>();
            for (int i = 0; i < packageList.Count; i++)
            {

                UTerminalService.InPacKageD_MoreInfo pacKageDMoreInfo = new UTerminalService.InPacKageD_MoreInfo();
                pacKageDMoreInfo.ColorId = packageList[i].ColorId;
                pacKageDMoreInfo.ItemAttribute1Id = packageList[i].ItemAttribute1Id;
                pacKageDMoreInfo.ItemAttribute2Id = packageList[i].ItemAttribute2Id;
                pacKageDMoreInfo.ItemAttribute3Id = packageList[i].ItemAttribute3Id;
                pacKageDMoreInfo.PackageTypeId = packageList[i].PackageTypeId;
                pacKageDMoreInfo.QualityId = packageList[i].QualityId;
                pacKageDMoreInfo.NetWeight = packageList[i].NetWeight;
                pacKageDMoreInfo.GrossWeight = packageList[i].GrossWeight;
                pacKageDMoreInfo.QtyFreePrm = packageList[i].QtyFreePrm;
                pacKageDMoreInfo.FreePrmMId = packageList[i].FreePrmMId;

                UTerminalService.InPacKageD inpackageD = new UTerminalService.InPacKageD();
                inpackageD.LineNo = (i + 1) * 10;
                inpackageD.LotId = packageList[i].LotId;
                inpackageD.ItemId = packageList[i].ItemId;
                inpackageD.PackageMId = packageList[i].PackageMId;
                inpackageD.PackageDetailType = 1;
                inpackageD.PackageMNo = packageList[i].PackageNo;
                inpackageD.Qty = packageList[i].Qty;
                inpackageD.UnitId = packageList[i].UnitId;

                inpackageD.MoreInfo = pacKageDMoreInfo;

                packageDList.Add(inpackageD);
            }
            param.Value.PacKageDList = packageDList.ToArray();
            UTerminalService.ServiceResultOfPackageInfo response = utermserv.CreatePackageTraMTransfer(param);
            if (response != null)
            {
                res.Success = response.Result;
                res.ErrorMessage = response.Message;
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            res.Result = new List<PackageDetailModel>();
            return res;
        }

        public ServiceResult<List<PackageDetailModel>> CreatePackageM(UserInfo token, int whouseId, int whouse2Id, DateTime docDate, string docNo, PackageDetailModel packageM, List<PackageDetailModel> packageList)
        {
            string documentNo = DateTime.Now.ToString("yyMMddHHmmssfff");
            using (var data = new DataClient())
            {
                var packages = packageList.Select(s => s.PackageNo).ToArray();
                if (packages != null && packages.Length > 0)
                {
                    var check = data.ExecuteScalar(string.Format(@"SELECT ""uyumsoft"".""zz_package_check_for_pallet""({0},{1},{2},'{3}')",
                          token.UserId, whouseId, whouse2Id, string.Join(",", packages)));
                    if (check != null && check.ToString().Length > 0)
                    {
                        throw new Exception(check.ToString());
                    }
                }

                object idval = data.ExecuteScalar("SELECT CONCAT('PO', LPAD(((NEXTVAL('zz_package_create_docno_id_seq'::REGCLASS))::CHARACTER VARYING)::TEXT, 12, '0'::TEXT))");
                if (idval != null)
                {
                    documentNo = idval.ToString();
                }
            }

            ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            UTerminalService.ServiceRequestOfInPacKageTraM param = new UTerminalService.ServiceRequestOfInPacKageTraM();
            param.Token = new UTerminalService.Token();
            param.Token.UserName = token.Username;
            param.Token.Password = token.Password;
            param.Token.BranchId = token.BranchId;
            param.Token.CoId = token.CoId;
            param.Value = new UTerminalService.InPacKageTraM();
            param.Value.DepotId = whouseId;
            param.Value.Depo2Id = whouse2Id;
            param.Value.DocDate = DateTime.Today;
            param.Value.DocNo = documentNo;//docNo;
            param.Value.IsDocNoCreateAuto = false;
            param.Value.Note1 = packageM.Note;

            UTerminalService.InPacKageTraM_MoreInfo pacKageTraMMoreInfo = new UTerminalService.InPacKageTraM_MoreInfo();
            pacKageTraMMoreInfo.ColorId = packageM.ColorId;
            pacKageTraMMoreInfo.ItemAttribute1Id = packageM.ItemAttribute1Id;
            pacKageTraMMoreInfo.ItemAttribute2Id = packageM.ItemAttribute2Id;
            pacKageTraMMoreInfo.ItemAttribute3Id = packageM.ItemAttribute3Id;
            pacKageTraMMoreInfo.LotId = packageM.LotId;
            pacKageTraMMoreInfo.ItemId = packageM.ItemId;
            pacKageTraMMoreInfo.PackageTypeId = packageM.PackageTypeId;
            pacKageTraMMoreInfo.QualityId = packageM.QualityId;
            pacKageTraMMoreInfo.Tare = packageM.Tare;

            pacKageTraMMoreInfo.SetOperationType = true;
            pacKageTraMMoreInfo.PackageOperationType = 2; // Palet
            pacKageTraMMoreInfo.IsNotTransfer = true;
            pacKageTraMMoreInfo.ReadDocTraIdType = 2; //Ambalaj Giriş

            decimal totalQty = 0;
            List<UTerminalService.InPacKageD> packageDList = new List<UTerminalService.InPacKageD>();
            for (int i = 0; i < packageList.Count; i++)
            {

                UTerminalService.InPacKageD_MoreInfo pacKageDMoreInfo = new UTerminalService.InPacKageD_MoreInfo();
                pacKageDMoreInfo.ColorId = packageList[i].ColorId;
                pacKageDMoreInfo.ItemAttribute1Id = packageList[i].ItemAttribute1Id;
                pacKageDMoreInfo.ItemAttribute2Id = packageList[i].ItemAttribute2Id;
                pacKageDMoreInfo.ItemAttribute3Id = packageList[i].ItemAttribute3Id;
                pacKageDMoreInfo.PackageTypeId = packageList[i].PackageTypeId;
                pacKageDMoreInfo.QualityId = packageList[i].QualityId;
                pacKageDMoreInfo.NetWeight = packageList[i].NetWeight;
                pacKageDMoreInfo.GrossWeight = packageList[i].GrossWeight;
                pacKageDMoreInfo.QtyFreePrm = packageList[i].QtyFreePrm;
                pacKageDMoreInfo.FreePrmMId = packageList[i].FreePrmMId;

                pacKageTraMMoreInfo.UnitId = packageList[i].UnitId;

                UTerminalService.InPacKageD inpackageD = new UTerminalService.InPacKageD();
                inpackageD.LineNo = (i + 1) * 10;
                inpackageD.LotId = packageList[i].LotId;
                inpackageD.ItemId = packageList[i].ItemId;
                inpackageD.PackageMId = packageList[i].PackageMId;
                inpackageD.PackageDetailType = 1;
                inpackageD.PackageMNo = packageList[i].PackageNo;
                inpackageD.Qty = 1;
                totalQty += packageList[i].Qty;
                inpackageD.UnitId = packageList[i].UnitId;

                inpackageD.MoreInfo = pacKageDMoreInfo;

                packageDList.Add(inpackageD);
            }

            pacKageTraMMoreInfo.Qty = totalQty;
            param.Value.MoreInfo = pacKageTraMMoreInfo;
            param.Value.PacKageDList = packageDList.ToArray();
            UTerminalService.ServiceResultOfPackageInfo response = utermserv.CreatePackageTraMTransfer(param);
            if (response != null)
            {
                res.Success = response.Result;
                res.ErrorMessage = response.Message;
                if (response.Value != null)
                {
                    res.Result = new List<PackageDetailModel>();
                    res.Result.Add(new PackageDetailModel
                    {
                        PackageNo = response.Value.PackageNo,
                        PackageMId = response.Value.PackageMId,
                        PackageDId = response.Value.PackageTraMId
                    });
                }
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            return res;
        }

        public ServiceResult<List<PackageDetailModel>> CreatePallet(UserInfo token, PackageFilterModel filterModel, PackageDetailModel packageM, List<PackageDetailModel> packageList)
        {
            ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            string documentNo = DateTime.Now.ToString("yyMMddHHmmssfff");
            using (var data = new DataClient())
            {
                var packages = packageList.Select(s => s.PackageNo).ToArray();
                if (packages != null && packages.Length > 0)
                {
                    var check = data.ExecuteScalar(string.Format(@"SELECT ""uyumsoft"".""zz_package_check_for_pallet""({0},{1},{2},'{3}')",
                          token.UserId, filterModel.WhouseId, filterModel.Whouse2Id, string.Join(",", packages)));
                    if (check != null && check.ToString().Length > 0)
                    {
                        throw new Exception(check.ToString());
                    }
                }

                object idval = data.ExecuteScalar("SELECT CONCAT('PO', LPAD(((NEXTVAL('zz_package_create_docno_id_seq'::REGCLASS))::CHARACTER VARYING)::TEXT, 12, '0'::TEXT))");
                if (idval != null)
                {
                    documentNo = idval.ToString();
                }

                DocTraInfo traInfo = data.Select<DocTraInfo>(string.Format(@"SELECT pf.package_doc_tra_id,dt.doc_tra_id,dt.doc_tra_code,dt.description,dt.inventory_status FROM gnlp_branch_profile pf LEFT JOIN gnld_doc_tra dt ON pf.package_doc_tra_id = dt.doc_tra_id 
WHERE pf.branch_id = {0} AND pf.description = '{1}'", token.BranchId, token.Username))?.FirstOrDefault();

                ServiceRequestOfInPacKageTraM param = new ServiceRequestOfInPacKageTraM();
                param.Token = new SarcamUvtService.Token()
                {
                    UserName = token.Username,
                    Password = token.Password,
                    CoId = token.CoId,
                    BranchId = token.BranchId
                };
                param.Value = new InPacKageTraM();
                param.Value.DepotId = filterModel.WhouseId;
                param.Value.Depo2Id = filterModel.Whouse2Id;
                param.Value.DocDate = DateTime.Today;
                param.Value.DocNo = documentNo;
                param.Value.Note1 = filterModel.Note;
                param.Value.PackageTypeId =
                param.Value.PackageTypeId = filterModel.PackageTypeId;
                param.Value.PackageOperationType = PackageOperationType.Palet;
                param.Value.MoreInfo = new InPacKageTraM_MoreInfo();
                param.Value.MoreInfo.ColorId = packageM.ColorId;
                param.Value.MoreInfo.ItemAttribute1Id = packageM.ItemAttribute1Id;
                param.Value.MoreInfo.ItemAttribute2Id = packageM.ItemAttribute2Id;
                param.Value.MoreInfo.ItemAttribute3Id = packageM.ItemAttribute3Id;
                param.Value.MoreInfo.LotId = packageM.LotId;
                param.Value.MoreInfo.ItemId = packageM.ItemId;
                param.Value.MoreInfo.UnitId = packageM.UnitId;
                param.Value.MoreInfo.QualityId = packageM.QualityId;
                param.Value.MoreInfo.Tare = packageM.Tare;
                param.Value.MoreInfo.PackageOperationType = 2;
                param.Value.LocationId = filterModel.LocationId;
                if (traInfo != null)
                {
                    param.Value.DocTraId = traInfo.doc_tra_id;
                }
                else
                {
                    param.Value.DocTraId = 2863;
                }
                decimal totalQty = 0;
                decimal netQty = 0;
                List<InPacKageD> pacKageDList = new List<InPacKageD>();
                for (int i = 0; i < packageList.Count; i++)
                {
                    InPacKageD pacKageD = new InPacKageD();
                    pacKageD.LineNo = (i + 1) * 10;
                    pacKageD.PackageMId = packageList[i].PackageMId;
                    pacKageD.PackageMNo = packageList[i].PackageNo;
                    pacKageD.ItemId = packageList[i].ItemId;
                    pacKageD.UnitId = packageList[i].UnitId;
                    pacKageD.QtyFreePrm = packageList[i].QtyFreePrm;
                    pacKageD.QtyFreeSec = packageList[i].QtyFreeSec;
                    pacKageD.Qty = 1;
                    totalQty += packageList[i].Qty;
                    netQty += packageList[i].QtyFreePrm;
                    pacKageD.PackageDetailType = 1;//"A";
                    //pacKageD.PackageOperationType = "Giriş";

                    pacKageD.MoreInfo = new InPacKageD_MoreInfo();

                    pacKageD.MoreInfo.ColorId = packageList[i].ColorId;
                    pacKageD.MoreInfo.ItemAttribute1Id = packageList[i].ItemAttribute1Id;
                    pacKageD.MoreInfo.ItemAttribute2Id = packageList[i].ItemAttribute2Id;
                    pacKageD.MoreInfo.ItemAttribute3Id = packageList[i].ItemAttribute3Id;

                    pacKageD.MoreInfo.PackageTypeId = filterModel.PackageTypeId; // _ControlItem.PackageTypeId;
                    pacKageD.MoreInfo.QualityId = packageList[i].QualityId;
                    pacKageD.MoreInfo.NetWeight = packageList[i].NetWeight;
                    pacKageD.MoreInfo.GrossWeight = packageList[i].GrossWeight;
                    pacKageD.MoreInfo.QtyFreePrm = packageList[i].QtyFreePrm;
                    pacKageD.MoreInfo.QtyFreeSec = packageList[i].QtyFreeSec;
                    pacKageD.MoreInfo.FreePrmMId = packageList[i].FreePrmMId;

                    pacKageDList.Add(pacKageD);
                }
                param.Value.MoreInfo.Qty = totalQty;
                param.Value.PacKageDList = pacKageDList.ToArray();
                var result = GetSarcamUvtService().CreatePackageTraMTransfer(param);

                /*PackageTraM ambhareket = new PackageTraM();
                ambhareket.CoId = token.CoId;
                ambhareket.PackageTypeCode = packageTypeCode;
                ambhareket.BranchId = token.BranchId;
                ambhareket.WhouseId = whouseId;
                ambhareket.Whouse2Id = whouse2Id;
                ambhareket.PackageOperationType = "Palet";
                ambhareket.InventoryStatus = "Giriş";
                ambhareket.SourceApp = "Ambalaj";
                ambhareket.PTypes = "Empty";
                ambhareket.DocDate = DateTime.Today;
                ambhareket.DocNo = documentNo;
                if (traInfo != null)
                {
                    ambhareket.DocTraId = traInfo.doc_tra_id;
                }
                else
                {
                    ambhareket.DocTraId = 2863;
                }

                ambhareket.Note1 = note;

                ambhareket.ColorId = packageM.ColorId;
                ambhareket.ItemAttribute1Id = packageM.ItemAttribute1Id;
                ambhareket.ItemAttribute2Id = packageM.ItemAttribute2Id;
                ambhareket.ItemAttribute3Id = packageM.ItemAttribute3Id;
                ambhareket.LotId = packageM.LotId;
                ambhareket.ItemId = packageM.ItemId;
                ambhareket.UnitId = packageM.UnitId;
                ambhareket.QualityId = packageM.QualityId;

                ambhareket.Note1 = packageM.Note;
                ambhareket.Tare = packageM.Tare;
                decimal totalQty = 0;
                var details = new List<AmbalajHareketDetail>();
                for (int i = 0; i < packageList.Count; i++)
                {
                    AmbalajHareketDetail ambdetay = new AmbalajHareketDetail();
                    ambdetay.LineNo = (i + 1) * 10;
                    ambdetay.PackageMId = packageList[i].PackageMId;
                    ambdetay.DcardId = packageList[i].PackageMId;
                    ambdetay.PackageMNo = packageList[i].PackageNo;
                    ambdetay.ItemId = packageList[i].ItemId;
                    ambdetay.ItemCode = packageList[i].ItemCode;
                    ambdetay.UnitId = packageList[i].UnitId;
                    ambdetay.UnitCode = packageList[i].UnitCode;
                    ambdetay.QtyFreePrm = packageList[i].QtyFreePrm;
                    ambdetay.QtyFreeSec = packageList[i].QtyFreePrm;
                    ambdetay.Qty = 1;
                    totalQty += packageList[i].Qty;
                    ambdetay.PackageDetailType = "A";
                    ambdetay.PackageOperationType = "Giriş";
                    details.Add(ambdetay);
                }
                ambhareket.Qty = totalQty;
                ambhareket.UyumDetailItem = details.ToArray();
                UyumWebServ.UyumServiceRequestOfString Context = new UyumWebServ.UyumServiceRequestOfString();
                Context.Token = new UyumWebServ.UyumToken()
                {
                    UserName = token.Username,
                    Password = token.Password
                };
                Context.Value = ambhareket.ToXml();
                UyumWebServ.UyumServiceResponseOfString result = GetUyumWebServ().SaveUyumObjectFromXML(Context);*/
                if (result != null)
                {
                    if (result.Result)
                    {
                        //PackageTraM traM = (PackageTraM)BaseModel.FromXml(typeof(PackageTraM), result.Value);
                        //if (traM != null)
                        res.Success = true;
                        res.Result = new List<PackageDetailModel>();
                        res.Result.Add(new PackageDetailModel
                        {
                            PackageNo = result.Value.PackageNo,//traM.PackageNo,
                            PackageMId = result.Value.PackageMId, //traM.Id,
                            PackageDId = result.Value.PackageMId, //traM.Id
                        });

                        if (filterModel.Print)
                        {
                            using (DataClient db = new DataClient())
                            {
                                if (!db.Connect())
                                {
                                    res.Success = false;
                                    res.ErrorMessage = $"Db sunucusuna bağlanılamadı! {db.Message}";
                                }
                                else
                                {
                                    decimal raporkod = 119020716305259M;
                                    string procname = "RPP_INV_4025";

                                    var termparam = db.Select<TerminalParameter>(TerminalParameter.SELECT_SQL)?.FirstOrDefault();
                                    if (termparam != null)
                                    {
                                        if (termparam.report_code2 > 0) raporkod = termparam.report_code1;
                                        if (!string.IsNullOrEmpty(termparam.procedure_name2)) procname = termparam.procedure_name1;
                                    }

                                    //var objdesignCode = db.Select<string>($@"select distinct ent.add_string07 FROM invd_package_m pm left join prdt_worder_m wom on pm.worder_m_id = wom.worder_m_id left join find_entity ent on wom.entity_id = ent.entity_id where pm.package_no in ('{string.Join("','", packages)}')");
                                    var objdesignCode = db.Select<string>($@"SELECT DISTINCT ent.add_string07 FROM invd_package_m pm LEFT JOIN sarcam_package_detail  spd ON spd.package_id = pm.package_id LEFT JOIN find_entity ent ON ent.entity_id = spd.entity_id WHERE pm.package_no IN ('{string.Join("','", packages)}') AND ent.add_string07 IS NOT NULL");
                                    if (objdesignCode != null && objdesignCode.Count == 1)
                                    {
                                        if (objdesignCode[0] != null)
                                        {
                                            raporkod = Convert.ToDecimal(objdesignCode[0]);
                                        }
                                    }

                                    var profile = db.Select<BranchProfileModel>(string.Format(BranchProfileModel.SQL_SELECT, token.BranchId, token.Username))?.FirstOrDefault();
                                    if (profile == null || string.IsNullOrWhiteSpace(profile.worder_ac_op3_printer))
                                    {
                                        res.Success = false;
                                        res.ErrorMessage = $"İş yeri profil tanımı hatalı! `Üretim Safha Takibi` yazıcısı tanımlı değil! {token.Username}";
                                    }
                                    else
                                    {
                                        string[] parameterField = new string[] { "ppackage" };
                                        object[] parameterValue = new object[] { result.Value.PackageNo };

                                        Logger.WriteFileLog(new StringBuilder().Append("Yazdırma parametresi:").Append("ppackage")
                                            .Append(",Arg:").Append(result.Value.PackageNo).Append(",printer:").Append(profile.worder_ac_op3_printer)
                                            .Append(",raporkod:").Append(raporkod).Append(",procname:").Append(procname).ToString());

                                        var resstr = GetReportServ().SendDirectReport2(profile.worder_ac_op3_printer, token.UserId, token.Password, raporkod, procname, parameterField, parameterValue);
                                        res.Success = string.IsNullOrEmpty(resstr);
                                        res.ErrorMessage = resstr;
                                    }
                                }

                            }

                            //                            if (locationId > 0)
                            //                            {
                            //                                data.Execute(string.Format(@"UPDATE invd_package_m SET zz_sarcam_location_id = {0} WHERE package_id IN
                            //(SELECT package_m_id FROM invt_package_tra_d WHERE package_tra_m_id = {1})", locationId, traM.Id));
                            //                            }
                            res.Success = true;
                            res.ErrorMessage = string.Concat("işlem tamamlandı ", result.Value.PackageNo);
                        }
                    }
                    else
                    {
                        res.Success = false;
                        res.ErrorMessage = string.Concat("Sunucu hatası:", result.Message);
                    }
                }
                else
                {
                    res.Success = false;
                    res.ErrorMessage = "Sunucu yanıt vermedi!";
                }
            }

            //ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            //UTerminalService.ServiceRequestOfInPacKageTraM param = new UTerminalService.ServiceRequestOfInPacKageTraM();
            //param.Token = new UTerminalService.Token();
            //param.Token.UserName = token.Username;
            //param.Token.Password = token.Password;
            //param.Token.BranchId = token.BranchId;
            //param.Token.CoId = token.CoId;
            //param.Value = new UTerminalService.InPacKageTraM();
            //param.Value.DepotId = whouseId;
            //param.Value.Depo2Id = whouse2Id;
            //param.Value.DocDate = DateTime.Today;
            //param.Value.DocNo = documentNo;//docNo;
            //param.Value.IsDocNoCreateAuto = false;
            //param.Value.Note1 = packageM.Note;

            //InPacKageTraM_MoreInfo pacKageTraMMoreInfo = new InPacKageTraM_MoreInfo();
            //pacKageTraMMoreInfo.ColorId = packageM.ColorId;
            //pacKageTraMMoreInfo.ItemAttribute1Id = packageM.ItemAttribute1Id;
            //pacKageTraMMoreInfo.ItemAttribute2Id = packageM.ItemAttribute2Id;
            //pacKageTraMMoreInfo.ItemAttribute3Id = packageM.ItemAttribute3Id;
            //pacKageTraMMoreInfo.LotId = packageM.LotId;
            //pacKageTraMMoreInfo.ItemId = packageM.ItemId;
            //pacKageTraMMoreInfo.PackageTypeId = packageM.PackageTypeId;
            //pacKageTraMMoreInfo.QualityId = packageM.QualityId;
            //pacKageTraMMoreInfo.Tare = packageM.Tare;

            //pacKageTraMMoreInfo.SetOperationType = true;
            //pacKageTraMMoreInfo.PackageOperationType = 2; // Palet
            //pacKageTraMMoreInfo.IsNotTransfer = true;
            //pacKageTraMMoreInfo.ReadDocTraIdType = 2; //Ambalaj Giriş


            //List<UTerminalService.InPacKageD> packageDList = new List<UTerminalService.InPacKageD>();
            //for (int i = 0; i < packageList.Count; i++)
            //{

            //    InPacKageD_MoreInfo pacKageDMoreInfo = new InPacKageD_MoreInfo();
            //    pacKageDMoreInfo.ColorId = packageList[i].ColorId;
            //    pacKageDMoreInfo.ItemAttribute1Id = packageList[i].ItemAttribute1Id;
            //    pacKageDMoreInfo.ItemAttribute2Id = packageList[i].ItemAttribute2Id;
            //    pacKageDMoreInfo.ItemAttribute3Id = packageList[i].ItemAttribute3Id;
            //    pacKageDMoreInfo.PackageTypeId = packageList[i].PackageTypeId;
            //    pacKageDMoreInfo.QualityId = packageList[i].QualityId;
            //    pacKageDMoreInfo.NetWeight = packageList[i].NetWeight;
            //    pacKageDMoreInfo.GrossWeight = packageList[i].GrossWeight;
            //    pacKageDMoreInfo.QtyFreePrm = packageList[i].QtyFreePrm;
            //    pacKageDMoreInfo.FreePrmMId = packageList[i].FreePrmMId;

            //    pacKageTraMMoreInfo.UnitId = packageList[i].UnitId;

            //    UTerminalService.InPacKageD inpackageD = new UTerminalService.InPacKageD();
            //    inpackageD.LineNo = (i + 1) * 10;
            //    inpackageD.LotId = packageList[i].LotId;
            //    inpackageD.ItemId = packageList[i].ItemId;
            //    inpackageD.PackageMId = packageList[i].PackageMId;
            //    inpackageD.PackageDetailType = 1;
            //    inpackageD.PackageMNo = packageList[i].PackageNo;
            //    inpackageD.Qty = 1;
            //    totalQty += packageList[i].Qty;
            //    inpackageD.UnitId = packageList[i].UnitId;

            //    inpackageD.MoreInfo = pacKageDMoreInfo;

            //    packageDList.Add(inpackageD);
            //}

            //pacKageTraMMoreInfo.Qty = totalQty;
            //param.Value.MoreInfo = pacKageTraMMoreInfo;
            //param.Value.PacKageDList = packageDList.ToArray();
            //UTerminalService.ServiceResultOfPackageInfo response = utermserv.CreatePackageTraMTransfer(param);
            //if (response != null)
            //{
            //    res.Success = response.Result;
            //    res.ErrorMessage = response.Message;
            //    if (response.Value != null)
            //    {
            //        res.Result = new List<PackageDetailModel>();
            //        res.Result.Add(new PackageDetailModel
            //        {
            //            PackageNo = response.Value.PackageNo,
            //            PackageMId = response.Value.PackageMId,
            //            PackageDId = response.Value.PackageTraMId
            //        });
            //    }
            //}
            //else
            //{
            //    res.Success = false;
            //    res.ErrorMessage = "Sunucu yanıt vermedi!";
            //}

            return res;
        }
        public ServiceResult<List<PackageDetailModel>> CreatePackageCycleCountM(UserInfo token, int whouseId, string docNo, DateTime docDate, string note, List<PackageDetailModel> packageList)
        {
            ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            UTerminalService.ServiceRequestOfPackageCycleCountMParam param = new UTerminalService.ServiceRequestOfPackageCycleCountMParam();
            param.Token = new UTerminalService.Token();
            param.Token.UserName = token.Username;
            param.Token.Password = token.Password;
            param.Token.BranchId = token.BranchId;
            param.Token.CoId = token.CoId;
            param.Value = new UTerminalService.PackageCycleCountMParam();
            param.Value.WhouseId = whouseId;
            param.Value.DocDate = docDate.Date;
            param.Value.DocNo = docNo;
            //param.Value.NoteLarge = note;
            List<UTerminalService.PackageCycleCountDParam> packageDList = new List<UTerminalService.PackageCycleCountDParam>();
            for (int i = 0; i < packageList.Count; i++)
            {
                UTerminalService.PackageCycleCountDParam inpackageD = new UTerminalService.PackageCycleCountDParam();
                inpackageD.BwhLocationId = packageList[i].LocationId;
                inpackageD.PackageNo = packageList[i].PackageNo;
                packageDList.Add(inpackageD);
            }
            param.Value.PackageCycleCountlist = packageDList.ToArray();
            UTerminalService.ServiceResultOfInt32 response = utermserv.CreatePackageCycleCountM(param);
            if (response != null)
            {
                res.Success = response.Result;
                res.ErrorMessage = response.Message;
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            res.Result = new List<PackageDetailModel>();
            return res;
        }

        public ServiceResult<List<PackageDetailModel>> RevortPackage(UserInfo token, int whouseId, int packageMId, string packageNo)
        {
            ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            //UTerminalService.ServiceRequestOfPackageDetail param = new UTerminalService.ServiceRequestOfPackageDetail();
            //param.Token = new UTerminalService.Token();
            //param.Token.UserName = token.Username;
            //param.Token.Password = token.Password;
            //param.Token.CoId = token.CoId;
            //param.Token.BranchId = token.BranchId;
            //param.Value = new UTerminalService.PackageDetail();
            //param.Value.WhouseId = whouseId;
            //param.Value.PackageMId = packageMId;
            //param.Value.PackageNo = packageNo;

            ServiceRequestOfPackageDetail param = new ServiceRequestOfPackageDetail();
            param.Token = new SarcamUvtService.Token();
            param.Token.UserName = token.Username;
            param.Token.Password = token.Password;
            param.Token.CoId = token.CoId;
            param.Token.BranchId = token.BranchId;
            param.Value = new PackageDetail();
            param.Value.WhouseId = whouseId;
            param.Value.PackageMId = packageMId;
            param.Value.PackageNo = packageNo;

            ServiceResultOfString result = GetSarcamUvtService().RevortPackage(param);
            //UTerminalService.ServiceResultOfString result = utermserv.RevortPackage(param);
            if (result != null)
            {
                res.Success = result.Result;
                res.ErrorMessage = result.Message;
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            res.Result = new List<PackageDetailModel>();
            return res;
        }

        public ServiceResult<List<PackageDetailModel>> GetPackageMList(UserInfo token, int whouseId, string packageNo)
        {
            ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            List<PackageDetailModel> resp = null;
            UTerminalService.ServiceRequestOfInGetPacKageM param = new UTerminalService.ServiceRequestOfInGetPacKageM();
            param.Token = new UTerminalService.Token();
            param.Token.UserName = token.Username;
            param.Token.Password = token.Password;
            param.Token.CoId = token.CoId;
            param.Token.BranchId = token.BranchId;
            param.Value = new UTerminalService.InGetPacKageM();
            param.Value.PackageNo = packageNo;
            param.Value.WhouseId = whouseId;

            UTerminalService.ServiceResultOfListOfOutGetPacKageM result = utermserv.GetPackageMListInfo(param);
            if (result != null)
            {
                //Logger.WriteFileLog(new StringBuilder().Append("Ambalaj bilgisi:").Append("Detay:").Append(Logger.ToXml(result)).ToString());
                res.Success = result.Result;
                if (result.Result)
                {
                    resp = new List<PackageDetailModel>();
                    foreach (var item in result.Value)
                    {
                        PackageDetailModel packageInf = new PackageDetailModel();
                        packageInf.PackageNo = item.PackageMNo;
                        packageInf.PackageMId = item.PackageMId;
                        packageInf.PackageDId = item.PackageMId;
                        packageInf.Qty = item.Qty;
                        packageInf.ItemId = item.ItemId;
                        packageInf.ItemCode = item.ItemCode;
                        packageInf.ItemName = item.ItemName;
                        packageInf.UnitId = item.UnitId;
                        packageInf.UnitCode = item.UnitCode;
                        packageInf.LotId = item.LotId;
                        packageInf.LotCode = item.LotCode;
                        packageInf.ColorId = 0;
                        packageInf.ColorCode = "";
                        packageInf.QualityId = item.QualityId;
                        packageInf.QualityCode = item.QualityCode;
                        packageInf.ItemAttribute1Id = 0;
                        packageInf.ItemAttribute1Code = "";
                        packageInf.ItemAttribute2Id = 0;
                        packageInf.ItemAttribute2Code = "";
                        packageInf.ItemAttribute3Id = 0;
                        packageInf.ItemAttribute3Code = "";
                        packageInf.Selected = true;
                        resp.Add(packageInf);
                    }
                }
                res.ErrorMessage = result.Message;
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            res.Result = resp;
            return res;
        }

        public ServiceResult<List<PackageDetailModel>> GetRevortDepots()
        {
            ServiceResult<List<PackageDetailModel>> serviceResult = new ServiceResult<List<PackageDetailModel>>();
            var revortDepotsfile = HttpContext.Current.Server.MapPath($"~/RevortDepots.ini");
            if (File.Exists(revortDepotsfile))
            {
                serviceResult.ErrorMessage = File.ReadAllText(revortDepotsfile);
            }
            else
            {
                File.WriteAllText(revortDepotsfile, "C-8B-H1;C-8A-H1;C-8B-H2;C-8A-H2");
                serviceResult.ErrorMessage = "C-8B-H1;C-8A-H1;C-8B-H2;C-8A-H2";
            }
            return serviceResult;
        }

        public ServiceResult<List<PackageTypeModel>> GetPackageTypes(UserInfo token)
        {
            ServiceResult<List<PackageTypeModel>> res = new ServiceResult<List<PackageTypeModel>>();
            List<PackageTypeModel> resp = null;
            UTerminalService.ServiceRequestOfInt32 param = new UTerminalService.ServiceRequestOfInt32();
            param.Token = new UTerminalService.Token();
            param.Token.UserName = token.Username;
            param.Token.Password = token.Password;
            param.Token.CoId = token.CoId;
            param.Token.BranchId = token.BranchId;

            UTerminalService.ServiceResultOfListOfPackageTypeOut result = utermserv.GetPackageTypes(param);
            if (result != null)
            {
                //Logger.WriteFileLog(new StringBuilder().Append("Ambalaj bilgisi:").Append("Detay:").Append(Logger.ToXml(result)).ToString());
                res.Success = result.Result;
                if (result.Result)
                {
                    resp = new List<PackageTypeModel>();
                    foreach (var item in result.Value)
                    {
                        if (item.PackageTypeCode.StartsWith("P"))
                        {
                            PackageTypeModel packageType = new PackageTypeModel();
                            packageType.PackageTypeId = item.PackageTypeId;
                            packageType.PackageTypeCode = item.PackageTypeCode;
                            packageType.PackageTypeDesc = item.PackageTypeDesc;

                            resp.Add(packageType);
                        }
                    }
                }
                res.ErrorMessage = result.Message;
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            res.Result = resp;
            return res;
        }

        public ServiceResult<List<PackageDetailModel>> GetPackageMInfo(UserInfo token, string packageNo)
        {

            ServiceResult<List<PackageDetailModel>> res = new ServiceResult<List<PackageDetailModel>>();
            List<PackageDetailModel> resp = null;

            //UTerminalService.ServiceRequestOfInPacKageM param = new UTerminalService.ServiceRequestOfInPacKageM();

            //param.Token = new UTerminalService.Token();
            //param.Token.UserName = token.Username;
            //param.Token.Password = token.Password;
            //param.Token.CoId = token.CoId;
            //param.Token.BranchId = token.BranchId;
            //param.Value = new UTerminalService.InPacKageM();

            //param.Value.WhouseId = token.WhouseId;// firstRead_WareHouseId;
            //param.Value.PackageNo = packageNo;

            //param.Value.HasInputCriteria = true;
            //param.Value.InputOutputCriteria = 1 /*InputOutput.Giriş*/;

            SarcamUvtService.ServiceRequestOfInPacKageM param = new SarcamUvtService.ServiceRequestOfInPacKageM();
            param.Token = new SarcamUvtService.Token();
            param.Token.UserName = token.Username;
            param.Token.Password = token.Password;
            param.Token.CoId = token.CoId;
            param.Token.BranchId = token.BranchId;
            param.Value = new SarcamUvtService.InPacKageM();

            param.Value.WhouseId = token.WhouseId;// firstRead_WareHouseId;
            param.Value.PackageNo = packageNo;

            param.Value.HasInputCriteria = true;
            param.Value.InputOutputCriteria = 1 /*InputOutput.Giriş*/;

            SarcamUvtService.ServiceResultOfOutPacKageD result = GetSarcamUvtService().GetPackageMInfo(param);
            //UTerminalService.ServiceResultOfOutPacKageD result = utermserv.GetPackageMInfo(param);
            if (result != null)
            {
                //Logger.WriteFileLog(new StringBuilder().Append("Ambalaj bilgisi:").Append("Detay:").Append(Logger.ToXml(result)).ToString());
                res.Success = result.Result;
                if (result.Result)
                {
                    resp = new List<PackageDetailModel>();
                    PackageDetailModel packageInf = new PackageDetailModel();
                    packageInf.ItemId = result.Value.ItemId;
                    packageInf.PackageNo = result.Value.PackageNo;
                    packageInf.PackageMId = result.Value.PackageMId;
                    packageInf.Qty = result.Value.Qty;
                    packageInf.UnitId = result.Value.UnitId;
                    packageInf.LotId = result.Value.LotId;
                    packageInf.LotCode = result.Value.LotCode;
                    packageInf.ColorId = result.Value.ColorId;
                    packageInf.ColorCode = result.Value.ColorCode;
                    packageInf.QualityId = result.Value.QualityId;
                    packageInf.QualityCode = result.Value.QualityCode;
                    packageInf.ItemAttribute1Code = result.Value.ItemAttribute1Code;
                    packageInf.ItemAttribute2Code = result.Value.ItemAttribute2Code;
                    packageInf.ItemAttribute3Code = result.Value.ItemAttribute3Code;
                    packageInf.HasDetail = result.Value.HasDetail;
                    packageInf.Revort = result.Value.Revort;
                    packageInf.EntityId = result.Value.EntityId;
                    packageInf.EntityName = result.Value.EntityName;
                    packageInf.PackageTypeId = result.Value.PackageTypeId;
                    packageInf.FreePrmMId = result.Value.FreePrmMId;
                    packageInf.GrossWeight = result.Value.GrossWeight;
                    packageInf.NetWeight = result.Value.NetWeight;
                    packageInf.NetWeight = result.Value.NetWeight;
                    packageInf.QtyFreePrm = result.Value.QtyFreePrm;
                    packageInf.QtyFreeSec = result.Value.QtyFreeSec;

                    resp.Add(packageInf);
                }
                res.Result = resp;
                res.ErrorMessage = result.Message;
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            res.Result = resp;
            return res;
        }

        public ServiceResult<bool> PrintBarcode(UserInfo token, string barcode)
        {
            UTerminalService.ServiceRequestOfString param = new UTerminalService.ServiceRequestOfString();
            ServiceResult<bool> res = new ServiceResult<bool>();
            param.Value = barcode;
            param.Token = new UTerminalService.Token();
            param.Token.UserName = token.Username;
            param.Token.Password = token.Password;
            param.Token.CoId = token.CoId;
            param.Token.BranchId = token.BranchId;

            UTerminalService.ServiceResultOfBoolean response = utermserv.PackageBarcodePrint(param);

            if (response != null)
            {
                if (response.Result)
                {
                    res.Result = response.Value;
                    res.Success = response.Result;
                }
                else
                {
                    res.Result = response.Value;
                    res.Success = false;
                    res.ErrorMessage = response.Message;
                }
            }
            else
            {
                res.Success = false;
                res.ErrorMessage = "Sunucu yanıt vermedi!";
            }

            return res;
        }



    }
}