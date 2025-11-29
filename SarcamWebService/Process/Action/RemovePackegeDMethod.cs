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
    public class RemovePackegeDMethod : BaseMethod<Params.SelectParam>
    {
        public RemovePackegeDMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

                var result = new ResultObject<int>();
                using (var data = new DataClient())
                {
                    result.Status = data.Execute($"DELETE FROM invt_item_m_tmp WHERE source_m1_id = {serviceparam.InfoId}");
                    result.Message = data.Message;
                }

               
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