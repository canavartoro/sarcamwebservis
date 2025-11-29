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
    public class PackageCreateOrderShippingMethod : BaseMethod<Params.PackageCreateOrderShippingParam>
    {
        public PackageCreateOrderShippingMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var _SParam = new UTerminalService.ServiceRequestOfPackageCreateOrderShippingMOut();
                _SParam.Token = (UTerminalService.Token)serviceparam.Token;
                _SParam.Value = (UTerminalService.PackageCreateOrderShippingMOut)serviceparam;

                using (var data = new DataClient())
                {
                    object idval = data.ExecuteScalar("SELECT last_value + 1 \"id\" FROM invt_package_tra_m_package_tra_m_id_seq");
                    if (idval != null)
                    {
                        int rn = new Random().Next(10, 99);
                        _SParam.Value.IrsaliyeNo = string.Format("PS{0}{1:0000000000}", rn, idval);
                    }
                }

                var res = GetUTerminalService().PackageCreateOrderShipping(_SParam);

                var result = new ResultObject<int>();
                result.Status = res.Result;
                result.Message = res.Message;
                result.Values = res.Value;

                return result.ToString();
            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<int>()
                {
                    Status = false,
                    Message = exc.Message,
                    Values = -1
                }.ToString();
            }
        }
    }
}