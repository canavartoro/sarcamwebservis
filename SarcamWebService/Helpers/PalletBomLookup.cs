using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using SarcamWebService.Data;

namespace SarcamWebService.Helpers
{
	/// <summary>
	/// Palet Sevk okutması (GetPackageMInfoMethod) için ERP'deki
	///   UTerminalServices.GetPackageMInfo -> InvFuncs.GetPackageM (BomPacKageTraMGetItems = true)
	/// akışının veritabanından doğrudan okunan karşılığı. ERP login'i ve global kilit atlanır.
	///
	/// ERP mantığı (INVGlobalFuncs.cs):
	///  - Ambalaj: BRANCH_ID, PACKAGE_NO, WHOUSE_ID, INPUT_OUTPUT IN (1) ile bulunur.
	///  - BomPackageItems özyinelemelidir: detaysız ambalaj kendisi bir kalemdir; detaylı ambalajda
	///    INVD_PACKAGE_D satırları gezilir, PACKAGE_DETAIL_TYPE = 1 (A, alt ambalaj) ise alt ambalaja inilir,
	///    2 (S, stok) ise satır kalemdir.
	///  - Kalemler ItemId + ColorId + LotId + QualityId + ItemAttribute1/2/3Id ile birleştirilir (Qty toplanır,
	///    ilk kalemin diğer alanları kalır).
	///  - Her kalemin toleransı: INVD_BWH_ITEM yoksa 0; değer &lt;= 0 ise INVD_BRANCH_ITEM, o da &lt;= 0 ise INVD_ITEM.
	///
	/// Bulunamazsa veya hata olursa null döner; çağıran ERP yoluna düşer (hata mesajları ve seri/stok barkodu
	/// okuma gibi özel durumlar ERP'de kalır). MUSTERI_KONTROL ve BARCODE_DUYARLILIK_KAPAT kapalı varsayılır.
	/// </summary>
	public static class PalletBomLookup
	{
		private const int SOURCE_APP_AMBALAJ = 212;   // GNL.SourceApplication.Ambalaj
		private const int DETAIL_TYPE_PACKAGE = 1;    // GNL.PackageDetailType.A
		private const int MAX_DEPTH = 20;             // döngüsel veriye karşı koruma

		private const string TopSql = @"
SELECT p.package_id, p.package_no, p.source_d_id, p.package_type_id
FROM uyumsoft.invd_package_m p
WHERE p.branch_id = @branchid
  AND p.package_no = @packageno
  AND p.whouse_id = @whouseid
  AND p.input_output = 1
LIMIT 1";

		// ERP: PackageMCollection, filtre yalnızca PACKAGE_ID (alt ambalajlarda depo/giriş filtresi yok).
		private const string HeaderSql = @"
SELECT p.package_id, p.has_detail, p.source_d_id,
       p.item_id, i.item_code, i.item_name, p.unit_id, u.unit_code, p.qty,
       p.lot_id, l.lot_code, p.color_id, c.color_code, p.quality_id, q.quality_code,
       p.item_attribute1_id, a1.item_attribute_code AS item_attribute1_code,
       p.item_attribute2_id, a2.item_attribute_code AS item_attribute2_code,
       p.item_attribute3_id, a3.item_attribute_code AS item_attribute3_code,
       p.free_prm_m_id, fu.free_unit_code AS free_prm_m_code, p.qty_free_prm
FROM uyumsoft.invd_package_m p
LEFT JOIN uyumsoft.invd_item i ON i.item_id = p.item_id
LEFT JOIN uyumsoft.invd_unit u ON u.unit_id = p.unit_id
LEFT JOIN uyumsoft.invd_lot l ON l.lot_id = p.lot_id
LEFT JOIN uyumsoft.invd_color c ON c.color_id = p.color_id
LEFT JOIN uyumsoft.invd_quality q ON q.quality_id = p.quality_id
LEFT JOIN uyumsoft.invd_item_attribute a1 ON a1.item_attribute_id = p.item_attribute1_id
LEFT JOIN uyumsoft.invd_item_attribute a2 ON a2.item_attribute_id = p.item_attribute2_id
LEFT JOIN uyumsoft.invd_item_attribute a3 ON a3.item_attribute_id = p.item_attribute3_id
LEFT JOIN uyumsoft.invd_free_unit fu ON fu.free_unit_id = p.free_prm_m_id
WHERE p.package_id = ANY(@ids)";

		// ERP: PackageDCollection, filtre INVD_PACKAGE_D.PACKAGE_M_ID; sırası ERP'de de belirtilmemiş (fiziksel sıra).
		private const string DetailSql = @"
SELECT d.package_m_id, d.package_id, d.package_detail_type,
       d.item_id, i.item_code, i.item_name, d.unit_id, u.unit_code, d.qty,
       d.lot_id, l.lot_code, d.color_id, c.color_code, d.quality_id, q.quality_code,
       d.item_attribute1_id, a1.item_attribute_code AS item_attribute1_code,
       d.item_attribute2_id, a2.item_attribute_code AS item_attribute2_code,
       d.item_attribute3_id, a3.item_attribute_code AS item_attribute3_code,
       d.free_prm_m_id, fu.free_unit_code AS free_prm_m_code, d.qty_free_prm
FROM uyumsoft.invd_package_d d
LEFT JOIN uyumsoft.invd_item i ON i.item_id = d.item_id
LEFT JOIN uyumsoft.invd_unit u ON u.unit_id = d.unit_id
LEFT JOIN uyumsoft.invd_lot l ON l.lot_id = d.lot_id
LEFT JOIN uyumsoft.invd_color c ON c.color_id = d.color_id
LEFT JOIN uyumsoft.invd_quality q ON q.quality_id = d.quality_id
LEFT JOIN uyumsoft.invd_item_attribute a1 ON a1.item_attribute_id = d.item_attribute1_id
LEFT JOIN uyumsoft.invd_item_attribute a2 ON a2.item_attribute_id = d.item_attribute2_id
LEFT JOIN uyumsoft.invd_item_attribute a3 ON a3.item_attribute_id = d.item_attribute3_id
LEFT JOIN uyumsoft.invd_free_unit fu ON fu.free_unit_id = d.free_prm_m_id
WHERE d.package_m_id = ANY(@ids)
ORDER BY d.package_m_id, d.ctid";

		// ERP: INVHelperSelect.GetMaxTolerance / GetMinTolerance (depo -> işyeri -> stok kartı).
		private const string ToleranceSql = @"
SELECT it.item_id,
       bw.found AS bwh_found,
       bw.tolerance_max_so AS b_max_so, bw.tolerance_min_so AS b_min_so,
       bw.tolerance_max_po AS b_max_po, bw.tolerance_min_po AS b_min_po,
       br.tolerance_max_so AS r_max_so, br.tolerance_min_so AS r_min_so,
       br.tolerance_max_po AS r_max_po, br.tolerance_min_po AS r_min_po,
       it.tolerance_max_so AS i_max_so, it.tolerance_min_so AS i_min_so,
       it.tolerance_max_po AS i_max_po, it.tolerance_min_po AS i_min_po
FROM uyumsoft.invd_item it
LEFT JOIN LATERAL (
    SELECT 1 AS found, b.tolerance_max_so, b.tolerance_min_so, b.tolerance_max_po, b.tolerance_min_po
    FROM uyumsoft.invd_bwh_item b
    WHERE b.whouse_id = @whouseid AND b.branch_id = @branchid AND b.item_id = it.item_id
    LIMIT 1) bw ON true
LEFT JOIN LATERAL (
    SELECT r.tolerance_max_so, r.tolerance_min_so, r.tolerance_max_po, r.tolerance_min_po
    FROM uyumsoft.invd_branch_item r
    WHERE r.branch_id = @branchid AND r.item_id = it.item_id
    LIMIT 1) br ON true
WHERE it.item_id = ANY(@ids)";

		public static UTerminalService.OutPacKageD TryGet(int branchId, int whouseId, string packageNo)
		{
			if (string.IsNullOrEmpty(packageNo)) return null;

			try
			{
				using (var db = new DataClient())
				{
					if (!db.Connect()) return null;

					DataTable top = db.FillTable(TopSql, new[]
					{
						db.CreateDbParameter("branchid", branchId),
						db.CreateDbParameter("packageno", packageNo),
						db.CreateDbParameter("whouseid", whouseId)
					});
					if (top == null || top.Rows.Count == 0) return null;   // ERP'ye bırak (hata mesajı / seri okuma)

					DataRow topRow = top.Rows[0];
					int topId = DbValue.Int(topRow, "package_id");
					string topNo = DbValue.Str(topRow, "package_no");

					// Ambalaj ağacını seviye seviye topla: her seviye için 1 başlık + 1 detay sorgusu.
					var headers = new Dictionary<int, DataRow>();
					var details = new Dictionary<int, List<DataRow>>();
					var frontier = new List<int> { topId };
					int depth = 0;

					while (frontier.Count > 0)
					{
						if (++depth > MAX_DEPTH) return null;

						DataTable h = db.FillTable(HeaderSql, new[] { db.CreateDbParameter("ids", frontier.ToArray()) });
						if (h == null) return null;
						foreach (DataRow r in h.Rows) headers[DbValue.Int(r, "package_id")] = r;

						int[] withDetail = frontier.Where(id => headers.ContainsKey(id) && DbValue.Bool(headers[id], "has_detail")).ToArray();
						var next = new List<int>();
						if (withDetail.Length > 0)
						{
							DataTable d = db.FillTable(DetailSql, new[] { db.CreateDbParameter("ids", withDetail) });
							if (d == null) return null;
							foreach (DataRow r in d.Rows)
							{
								int parent = DbValue.Int(r, "package_m_id");
								List<DataRow> list;
								if (!details.TryGetValue(parent, out list)) details[parent] = list = new List<DataRow>();
								list.Add(r);

								if (DbValue.Int(r, "package_detail_type") == DETAIL_TYPE_PACKAGE)
								{
									int child = DbValue.Int(r, "package_id");
									if (child != 0 && !headers.ContainsKey(child) && !next.Contains(child)) next.Add(child);
								}
							}
						}
						frontier = next;
					}

					// ERP'deki özyinelemeyi aynı sırayla bellekte uygula.
					var bomItems = new List<UTerminalService.OutPacKageDBomItem>();
					Expand(topId, topNo, headers, details, bomItems, 0);

					// Toleranslar (ItemId != 0 olan kalemler).
					var tolerances = LoadTolerances(db, branchId, whouseId, bomItems.Select(b => b.ItemId).Where(i => i != 0).Distinct().ToArray());
					if (tolerances == null) return null;
					foreach (var b in bomItems)
					{
						Tolerance t;
						if (b.ItemId != 0 && tolerances.TryGetValue(b.ItemId, out t))
						{
							b.SalesToleranceMax = t.MaxSo;
							b.SalesToleranceMin = t.MinSo;
							b.PurchaseToleranceMax = t.MaxPo;
							b.PurchaseToleranceMin = t.MinPo;
						}
					}

					var result = new UTerminalService.OutPacKageD();
					result.SourceApp2 = SOURCE_APP_AMBALAJ;
					result.PackageMId = topId;
					result.PackageNo = topNo;
					result.SourceDId = DbValue.Int(topRow, "source_d_id");
					result.PackageTypeId = DbValue.Int(topRow, "package_type_id");
					result.BomItems = bomItems.ToArray();
					result.EntityId = 0;     // MUSTERI_KONTROL kapalıyken ERP de 0 / "" döner.
					result.EntityName = "";
					return result;
				}
			}
			catch (Exception ex)
			{
				Logger.WriteFileLog(new StringBuilder().Append("PalletBomLookup hata:").Append(ex.Message).Append(" Detay:").Append(ex.StackTrace).ToString());
				return null;
			}
		}

		// ERP: BomPackageItems(data, pOutPacKageD, packageMId, xPackageNo, xCombineItem: true)
		private static void Expand(int packageId, string topNo, Dictionary<int, DataRow> headers,
			Dictionary<int, List<DataRow>> details, List<UTerminalService.OutPacKageDBomItem> items, int depth)
		{
			if (depth > MAX_DEPTH) throw new InvalidOperationException("Ambalaj ağacı çok derin veya döngüsel: " + topNo);

			DataRow header;
			if (!headers.TryGetValue(packageId, out header)) return;   // ERP: PackageMColl.Count == 0 -> return

			if (!DbValue.Bool(header, "has_detail"))
			{
				var item = ToBomItem(header, packageId, topNo);
				item.SourceDId = DbValue.Int(header, "source_d_id");    // yalnızca PackageMTo_OutPacKageDBomItem doldurur
				AddOrCombine(items, item);
				return;
			}

			List<DataRow> rows;
			if (!details.TryGetValue(packageId, out rows)) return;
			foreach (DataRow d in rows)
			{
				if (DbValue.Int(d, "package_detail_type") == DETAIL_TYPE_PACKAGE)
					Expand(DbValue.Int(d, "package_id"), topNo, headers, details, items, depth + 1);
				else
					AddOrCombine(items, ToBomItem(d, packageId, topNo));
			}
		}

		private static UTerminalService.OutPacKageDBomItem ToBomItem(DataRow r, int packageMId, string topNo)
		{
			return new UTerminalService.OutPacKageDBomItem
			{
				ItemId = DbValue.Int(r, "item_id"),
				ItemCode = DbValue.Str(r, "item_code"),
				ItemName = DbValue.Str(r, "item_name"),
				LotId = DbValue.Int(r, "lot_id"),
				LotCode = DbValue.Str(r, "lot_code"),
				ColorId = DbValue.Int(r, "color_id"),
				ColorCode = DbValue.Str(r, "color_code"),
				QualityId = DbValue.Int(r, "quality_id"),
				QualityCode = DbValue.Str(r, "quality_code"),
				ItemAttribute1Id = DbValue.Int(r, "item_attribute1_id"),
				ItemAttribute1Code = DbValue.Str(r, "item_attribute1_code"),
				ItemAttribute2Id = DbValue.Int(r, "item_attribute2_id"),
				ItemAttribute2Code = DbValue.Str(r, "item_attribute2_code"),
				ItemAttribute3Id = DbValue.Int(r, "item_attribute3_id"),
				ItemAttribute3Code = DbValue.Str(r, "item_attribute3_code"),
				PackageMId = packageMId,
				PackageMNo = topNo,
				PackageTypeId = 0,
				UnitId = DbValue.Int(r, "unit_id"),
				UnitCode = DbValue.Str(r, "unit_code"),
				Qty = DbValue.Dec(r, "qty"),
				FreePrmMCode = DbValue.Str(r, "free_prm_m_code"),
				FreePrmMId = DbValue.Int(r, "free_prm_m_id"),
				QtyFreePrm = DbValue.Dec(r, "qty_free_prm")
			};
		}

		// ERP: AddOrCombineItem
		private static void AddOrCombine(List<UTerminalService.OutPacKageDBomItem> list, UTerminalService.OutPacKageDBomItem add)
		{
			var main = list.FirstOrDefault(n => n.ItemId == add.ItemId &&
												n.ColorId == add.ColorId &&
												n.LotId == add.LotId &&
												n.QualityId == add.QualityId &&
												n.ItemAttribute1Id == add.ItemAttribute1Id &&
												n.ItemAttribute2Id == add.ItemAttribute2Id &&
												n.ItemAttribute3Id == add.ItemAttribute3Id);
			if (main == null) list.Add(add);
			else main.Qty += add.Qty;
		}

		private class Tolerance
		{
			public decimal MaxSo, MinSo, MaxPo, MinPo;
		}

		private static Dictionary<int, Tolerance> LoadTolerances(DataClient db, int branchId, int whouseId, int[] itemIds)
		{
			var result = new Dictionary<int, Tolerance>();
			if (itemIds.Length == 0) return result;

			DataTable t = db.FillTable(ToleranceSql, new[]
			{
				db.CreateDbParameter("ids", itemIds),
				db.CreateDbParameter("whouseid", whouseId),
				db.CreateDbParameter("branchid", branchId)
			});
			if (t == null) return null;

			foreach (DataRow r in t.Rows)
			{
				bool bwh = DbValue.Int(r, "bwh_found") == 1;
				result[DbValue.Int(r, "item_id")] = new Tolerance
				{
					MaxSo = Pick(bwh, r, "max_so"),
					MinSo = Pick(bwh, r, "min_so"),
					MaxPo = Pick(bwh, r, "max_po"),
					MinPo = Pick(bwh, r, "min_po")
				};
			}
			return result;
		}

		// Depo stok kartı yoksa 0 (ERP geri düşmez); değer <= 0 ise işyeri, o da <= 0 ise stok kartı.
		private static decimal Pick(bool bwhFound, DataRow r, string suffix)
		{
			if (!bwhFound) return 0m;
			decimal v = DbValue.Dec(r, "b_" + suffix);
			if (v > 0) return v;
			v = DbValue.Dec(r, "r_" + suffix);
			if (v > 0) return v;
			return DbValue.Dec(r, "i_" + suffix);
		}
	}

	/// <summary>DataRow değerlerini DBNull güvenli okur.</summary>
	internal static class DbValue
	{
		public static string Str(DataRow row, string column)
		{
			object v = row[column];
			return v == null || v == DBNull.Value ? null : v.ToString();
		}

		public static int Int(DataRow row, string column)
		{
			object v = row[column];
			return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
		}

		public static decimal Dec(DataRow row, string column)
		{
			object v = row[column];
			return v == null || v == DBNull.Value ? 0m : Convert.ToDecimal(v);
		}

		public static bool Bool(DataRow row, string column)
		{
			object v = row[column];
			if (v == null || v == DBNull.Value) return false;
			if (v is bool) return (bool)v;
			return Convert.ToInt32(v) != 0;
		}
	}
}
