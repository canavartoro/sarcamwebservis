using System.Data;
using SarcamWebService.Data;

namespace SarcamWebService.Helpers
{
	/// <summary>zz_sp_quality_re_control_get sonucu. Id &gt; 0 ise kontrol geçti.</summary>
	public class QualityControlResult
	{
		public bool Ok { get; set; }
		public int Id { get; set; }
		public string Message { get; set; }
	}

	/// <summary>
	/// Kalite kontrol fonksiyonunu tek yerden çağırır.
	/// Hem REST QualityReControlGetMethod hem de SOAP searchPackageMethod (transfer okutması) kullanır.
	/// status ==> 1:Yeniden Kontrol; 2:Numune Alma; 3:Kalite Kontrol; 4:Ambalaj Transfer
	/// </summary>
	public static class QualityControlHelper
	{
		public static QualityControlResult Check(DataClient db, string packageNo, int status)
		{
			// Barkod parametre olarak gönderiliyor: SQL injection'ı önler ve sorgu planı tekrar kullanılabilir.
			DataTable table = db.FillTable(
				@"SELECT * from ""uyumsoft"".""zz_sp_quality_re_control_get""(@packageno::varchar, @infoid::int4)",
				new[]
				{
					db.CreateDbParameter("packageno", packageNo ?? string.Empty),
					db.CreateDbParameter("infoid", status)
				});

			if (table != null && table.Rows.Count > 0)
			{
				int id;
				int.TryParse(table.Rows[0][0].ToString(), out id);
				return new QualityControlResult
				{
					Ok = id > 0,
					Id = id,
					Message = table.Rows[0][1].ToString()
				};
			}

			// Fonksiyon RAISE EXCEPTION ile durduysa (parti tarihi geçmiş, FIFO) mesaj db.Message'ta.
			return new QualityControlResult
			{
				Ok = false,
				Id = 0,
				Message = "Server hatası " + db.Message
			};
		}

		public static QualityControlResult Check(string packageNo, int status)
		{
			using (var db = new DataClient())
			{
				if (!db.Connect())
				{
					return new QualityControlResult { Ok = false, Message = "Db sunucusuna bağlanılamadı! " + db.Message };
				}
				return Check(db, packageNo, status);
			}
		}
	}
}
