using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
    public class GetTransportTypesMethod : BaseMethod<Params.SelectParam>
    {
        public GetTransportTypesMethod(HttpContext context) : base(context) { }

        public override string Execute()
        {
            try
            {
                var result = new ResultObject<TransportTypesInf>();
                var valid = IsValidate();
                if (valid != null)
                {
                    return valid.ToString();
                }

//                using (var data = new Data.DataClient())
//                {
//                    var transportTypes = data.Select<UTerminalService.NameIdItem>(@"SELECT transport_type_id ""Id"",transport_type_code || ' ' || description || ' (' || CASE transport_type 
//WHEN 1 THEN 'Karayolu'
//WHEN 2 THEN 'Denizyolu'
//WHEN 3 THEN 'Havayolu'
//WHEN 4 THEN 'Demiryolu'
//WHEN 5 THEN 'Posta'
//WHEN 6 THEN 'ÇokluTaşıma'
//WHEN 7 THEN 'TekYon'
//WHEN 8 THEN 'ÇiftYon'
//ELSE '?' END || ')' ""Name"", transport_type
//FROM psmd_transport_type WHERE is_passive = 0");
//                }

                var res1 = GetUTerminalService().GetTransportTypes(new SarcamWebService.UTerminalService.ServiceRequestOfString
                {
                    Token = (UTerminalService.Token)serviceparam.Token,
                    Value = ""
                });

                result.Values = new TransportTypesInf();

                result.Message = !string.IsNullOrEmpty(res1.Message) ? res1.Message : string.Empty;
                if (res1.Value != null)
                    result.Values.TransportTypes = new List<UTerminalService.NameIdItem>(res1.Value);
                else
                    result.Values.TransportTypes = new List<UTerminalService.NameIdItem>();

                var res2 = GetUTerminalService().GetTransporters(new SarcamWebService.UTerminalService.ServiceRequestOfString
                {
                    Token = (UTerminalService.Token)serviceparam.Token,
                    Value = ""
                });

                if (res2.Value != null)
                    result.Values.Transporters = new List<UTerminalService.NameIdItem>(res2.Value);
                else
                    result.Values.Transporters = new List<UTerminalService.NameIdItem>();

                result.Status = res1.Result && res2.Result;

                return result.ToString();

            }
            catch (Exception exc)
            {
                Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
                return new ResultObject<List<UTerminalService.NameIdItem>>()
                {
                    Status = false,
                    Message = exc.Message
                }.ToString();
            }
        }
    }
}