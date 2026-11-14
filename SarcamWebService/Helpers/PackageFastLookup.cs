using System;
using System.Configuration;
using System.Data;
using System.Text;
using SarcamWebService.Data;
using SarcamWebService.Models;

namespace SarcamWebService.Helpers
{
	/// <summary>
	/// Ambalaj okutmada ERP servisine (her çağrıda login + global kilit) gitmeden
	/// INVD_PACKAGE_M'den doğrudan okuma yapar.
	///
	/// Sorgular ERP'deki INV.PackageMCollection join'lerinin karşılığıdır:
	///   UTerminalServices.GetPackageInfo      -> TryGetPackageInfo
	///   SarcamUvtCodes.GetPackageMInfo        -> TryGetPackageMInfo
	///
	/// Yalnızca "ambalaj bulundu" durumunu karşılar. Bulunamazsa, hata olursa veya ERP'nin
	/// ek kontrol yaptığı bir durum varsa (işyeri stok kartı yok gibi) null döner ve
	/// çağıran taraf eskisi gibi ERP'ye gider. Böylece hata mesajları ve özel durumlar
	/// (seri/stok barkodu okuma vb.) ERP'de kalır.
	/// </summary>
	public static class PackageFastLookup
	{
		private const int INPUT_OUTPUT_GIRIS = 1;

		public static bool Enabled
		{
			get
			{
				string value = ConfigurationManager.AppSettings["FastPackageLookup"];
				return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
			}
		}

		private const string SelectSql = @"
SELECT p.package_id, p.package_no, p.qty, p.unit_id, p.item_id, p.co_id, p.branch_id,
       p.lot_id, l.lot_code,
       p.color_id, c.color_code,
       p.quality_id, q.quality_code,
       p.item_attribute1_id, a1.item_attribute_code AS item_attribute1_code,
       p.item_attribute2_id, a2.item_attribute_code AS item_attribute2_code,
       p.item_attribute3_id, a3.item_attribute_code AS item_attribute3_code,
       p.has_detail, p.revort, p.package_type_id, p.free_prm_m_id,
       p.gross_weight, p.net_weight, p.qty_free_prm, p.qty_free_sec{0}
FROM uyumsoft.invd_package_m p
LEFT JOIN uyumsoft.invd_lot l ON l.lot_id = p.lot_id
LEFT JOIN uyumsoft.invd_color c ON c.color_id = p.color_id
LEFT JOIN uyumsoft.invd_quality q ON q.quality_id = p.quality_id
LEFT JOIN uyumsoft.invd_item_attribute a1 ON a1.item_attribute_id = p.item_attribute1_id
LEFT JOIN uyumsoft.invd_item_attribute a2 ON a2.item_attribute_id = p.item_attribute2_id
LEFT JOIN uyumsoft.invd_item_attribute a3 ON a3.item_attribute_id = p.item_attribute3_id
WHERE p.package_no = @packageno
  AND p.whouse_id = @whouseid
  AND p.input_output = @inputoutput{1}
LIMIT 1";

		/// <summary>Ambalaj Transfer: UTerminalServices.GetPackageInfo karşılığı.</summary>
		public static PackageDetailModel TryGetPackageInfo(int whouseId, string packageNo)
		{
			DataRow row = QueryPackage(string.Format(SelectSql, "", ""), packageNo, whouseId, null);
			if (row == null) return null;

			// PackageHelper.GetPackageInfo'nun ERP cevabından doldurduğu alanların aynısı.
			var p = new PackageDetailModel();
			p.PackageNo = AsString(row, "package_no");
			p.PackageMId = AsInt(row, "package_id");
			p.PackageDId = AsInt(row, "package_id");
			p.Qty = AsDecimal(row, "qty");
			p.UnitId = AsInt(row, "unit_id");
			p.LotId = AsInt(row, "lot_id");
			p.ColorId = AsInt(row, "color_id");
			p.ColorCode = AsString(row, "color_code");
			p.QualityId = AsInt(row, "quality_id");
			p.QualityCode = AsString(row, "quality_code");
			p.ItemAttribute1Id = AsInt(row, "item_attribute1_id");
			p.ItemAttribute1Code = AsString(row, "item_attribute1_code");
			p.ItemAttribute2Id = AsInt(row, "item_attribute2_id");
			p.ItemAttribute2Code = AsString(row, "item_attribute2_code");
			p.ItemAttribute3Id = AsInt(row, "item_attribute3_id");
			p.ItemAttribute3Code = AsString(row, "item_attribute3_code");
			p.ItemId = AsInt(row, "item_id");
			return p;
		}

		/// <summary>Ambalaj Yapma: SarcamUvtCodes.GetPackageMInfo karşılığı (MUSTERI_KONTROL kapalı varsayımıyla).</summary>
		public static PackageDetailModel TryGetPackageMInfo(int branchId, int whouseId, string packageNo)
		{
			// ERP, stok kartı olan ambalajlarda işyeri stok kartını (INVD_BRANCH_ITEM) arar, yoksa hata verir.
			// O kontrolü aynı sorguda yapıp, kart yoksa ERP'ye bırakıyoruz (aynı hata mesajı için).
			string sql = string.Format(SelectSql,
				@",
       EXISTS (SELECT 1 FROM uyumsoft.invd_branch_item bi
               WHERE bi.co_id = p.co_id AND bi.branch_id = p.branch_id AND bi.item_id = p.item_id) AS has_branch_item",
				@"
  AND p.branch_id = @branchid");

			DataRow row = QueryPackage(sql, packageNo, whouseId, branchId);
			if (row == null) return null;

			if (AsInt(row, "item_id") != 0 && !AsBool(row, "has_branch_item")) return null;

			// PackageHelper.GetPackageMInfo'nun ERP cevabından doldurduğu alanların aynısı.
			// (ERP yolu ItemAttribute*Id alanlarını doldurmuyor; davranış değişmesin diye burada da boş.)
			var p = new PackageDetailModel();
			p.ItemId = AsInt(row, "item_id");
			p.PackageNo = AsString(row, "package_no");
			p.PackageMId = AsInt(row, "package_id");
			p.Qty = AsDecimal(row, "qty");
			p.UnitId = AsInt(row, "unit_id");
			p.LotId = AsInt(row, "lot_id");
			p.LotCode = AsString(row, "lot_code");
			p.ColorId = AsInt(row, "color_id");
			p.ColorCode = AsString(row, "color_code");
			p.QualityId = AsInt(row, "quality_id");
			p.QualityCode = AsString(row, "quality_code");
			p.ItemAttribute1Code = AsString(row, "item_attribute1_code");
			p.ItemAttribute2Code = AsString(row, "item_attribute2_code");
			p.ItemAttribute3Code = AsString(row, "item_attribute3_code");
			p.HasDetail = AsBool(row, "has_detail");
			p.Revort = AsBool(row, "revort");
			p.EntityId = 0;          // MUSTERI_KONTROL kapalıyken ERP de 0 / "" döner.
			p.EntityName = "";
			p.PackageTypeId = AsInt(row, "package_type_id");
			p.FreePrmMId = AsInt(row, "free_prm_m_id");
			p.GrossWeight = AsDecimal(row, "gross_weight");
			p.NetWeight = AsDecimal(row, "net_weight");
			p.QtyFreePrm = AsDecimal(row, "qty_free_prm");
			p.QtyFreeSec = AsDecimal(row, "qty_free_sec");
			return p;
		}

		private static DataRow QueryPackage(string sql, string packageNo, int whouseId, int? branchId)
		{
			if (string.IsNullOrEmpty(packageNo)) return null;

			try
			{
				using (var db = new DataClient())
				{
					if (!db.Connect()) return null;

					var parameters = branchId.HasValue
						? new[]
						{
							db.CreateDbParameter("packageno", packageNo),
							db.CreateDbParameter("whouseid", whouseId),
							db.CreateDbParameter("inputoutput", INPUT_OUTPUT_GIRIS),
							db.CreateDbParameter("branchid", branchId.Value)
						}
						: new[]
						{
							db.CreateDbParameter("packageno", packageNo),
							db.CreateDbParameter("whouseid", whouseId),
							db.CreateDbParameter("inputoutput", INPUT_OUTPUT_GIRIS)
						};

					DataTable table = db.FillTable(sql, parameters);
					if (table == null || table.Rows.Count == 0) return null;
					return table.Rows[0];
				}
			}
			catch (Exception ex)
			{
				// Hızlı yol hiçbir zaman okutmayı bozmasın: hata olursa ERP yoluna düşülür.
				Logger.WriteFileLog(new StringBuilder().Append("PackageFastLookup hata:").Append(ex.Message).Append(" Detay:").Append(ex.StackTrace).ToString());
				return null;
			}
		}

		private static string AsString(DataRow row, string column)
		{
			object v = row[column];
			return v == null || v == DBNull.Value ? null : v.ToString();
		}

		private static int AsInt(DataRow row, string column)
		{
			object v = row[column];
			return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
		}

		private static decimal AsDecimal(DataRow row, string column)
		{
			object v = row[column];
			return v == null || v == DBNull.Value ? 0m : Convert.ToDecimal(v);
		}

		private static bool AsBool(DataRow row, string column)
		{
			object v = row[column];
			if (v == null || v == DBNull.Value) return false;
			if (v is bool) return (bool)v;
			return Convert.ToInt32(v) != 0;
		}
	}
}
