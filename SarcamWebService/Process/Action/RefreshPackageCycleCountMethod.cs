using SarcamWebService.Data;
using SarcamWebService.Helpers;
using SarcamWebService.Models;
using SarcamWebService.Process.Objects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;

namespace SarcamWebService.Process.Action
{
	public class RefreshPackageCycleCountMethod : BaseMethod<Params.SelectParam>
	{
		public RefreshPackageCycleCountMethod(HttpContext context) : base(context) { }

		public override string Execute()
		{
			try
			{
				var valid = IsValidate();
				if (valid != null)
				{
					return valid.ToString();
				}

				ResultObject<List<PackageDetailModel>> jsonObject = new ResultObject<List<PackageDetailModel>>();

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

					if (serviceparam.Filter == "T")
					{
						jsonObject.Values = db.Select<PackageDetailModel>(string.Format(PackageDetailModel.SQL_STRING, serviceparam.InfoId));
						PackageDetailModel.FillCounts(jsonObject.Values);
						if (jsonObject.Values != null)
						{
							jsonObject.RowCount = jsonObject.Values.Sum(x => x.Adet);
						}
					}
					else
					{
						jsonObject.Values = db.Select<PackageDetailModel>(string.Format(PackageDetailModel.SUMMARY_SQL_STRING, serviceparam.InfoId));
						if (jsonObject.Values != null)
						{
							jsonObject.RowCount = 1;
						}
					}

					jsonObject.Status = true;

				}
				return jsonObject.ToString();
			}
			catch (Exception exc)
			{
				Logger.WriteFileLog(new StringBuilder().Append("Genel hata:").Append(exc.Message).Append("Detay:").Append(exc.StackTrace).ToString());
				return new ResultObject<List<PackageDetailModel>>()
				{
					Status = false,
					Message = exc.Message
				}.ToString();
			}
		}
	}


}

