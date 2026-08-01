using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Process.Objects;

namespace SarcamWebService.Process.Action
{
	public class ShowReportMethod : BaseMethod<Params.SelectParam>
	{
		public ShowReportMethod(HttpContext context) : base(context) { }

		public override string Execute()
		{
			try
			{
				var valid = IsValidate();
				if (valid != null)
				{
					return valid.ToString();
				}

				ResultObject<string> jsonObject = new ResultObject<string>();

				using (DataClient db = new DataClient())
				{
					if (!db.Connect())
					{
						return new ResultObject<int>()
						{
							Status = false,
							Message = $"Db sunucusuna bağlanılamadı! {db.Message}"
						}.ToString();
					}

					int userId = serviceparam.Token.UserId;
					string userPassword = serviceparam.Token.Password;
					decimal reportCode = 125073113522672;
					string procecureName = "xrpp_prd_9012";
					string[] parameterField = new string[] { "pwordermid" };
					object[] parameterValue = new object[] { serviceparam.InfoId};

					string fileName = Guid.NewGuid().ToString();
					var resarr = GetReportServ().GetReportPdf(userId, userPassword, reportCode, procecureName, parameterField, parameterValue);

					if(resarr != null && resarr.Length> 0)
					{
						string logdir = HttpContext.Current.Server.MapPath($"~/RPR/");
						if (!Directory.Exists(logdir)) Directory.CreateDirectory(logdir);

						using (FileStream filewriter = new FileStream(HttpContext.Current.Server.MapPath($"~/RPR/{fileName}.pdf"),FileMode.OpenOrCreate,FileAccess.Write))
						{
							using (BinaryWriter br = new BinaryWriter(filewriter))
							{
								br.Write(resarr);
							}
						}
					}


					jsonObject.Values = $"/RPR/{fileName}.pdf";
					jsonObject.Status = true;
					jsonObject.Message = "";

				}
				return jsonObject.ToString();
			}
			catch (Exception exc)
			{
				Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
				return new ResultObject<string>()
				{
					Status = false,
					Message = exc.Message
				}.ToString();
			}
		}
	}
}