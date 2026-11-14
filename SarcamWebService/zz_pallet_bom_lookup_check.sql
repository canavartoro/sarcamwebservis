-- Palet Sevk doğrudan okuma (PalletBomLookup) doğrulama sorguları.
-- 'BURAYA_PALET_BARKOD', depo ve işyeri id'lerini gerçek değerlerle değiştirin.

-- 1) Kolonlar var mı? Hata vermemeli.
SELECT package_m_id, package_id, package_detail_type, item_id, unit_id, qty, lot_id, color_id, quality_id,
       item_attribute1_id, item_attribute2_id, item_attribute3_id, free_prm_m_id, qty_free_prm
FROM uyumsoft.invd_package_d LIMIT 1;

SELECT tolerance_max_so, tolerance_min_so, tolerance_max_po, tolerance_min_po FROM uyumsoft.invd_bwh_item LIMIT 1;
SELECT tolerance_max_so, tolerance_min_so, tolerance_max_po, tolerance_min_po FROM uyumsoft.invd_branch_item LIMIT 1;
SELECT tolerance_max_so, tolerance_min_so, tolerance_max_po, tolerance_min_po FROM uyumsoft.invd_item LIMIT 1;

-- 2) Gerekli index'ler var mı? (package_m_id ile başlayan ve whouse_id/branch_id/item_id içeren index'ler)
SELECT tablename, indexname, indexdef FROM pg_indexes
WHERE schemaname = 'uyumsoft' AND tablename IN ('invd_package_d', 'invd_bwh_item')
ORDER BY tablename, indexname;

-- Yoksa (2. sorguda package_m_id ile BAŞLAYAN index görmüyorsanız):
-- CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_zz_invd_package_d_package_m_id ON uyumsoft.invd_package_d (package_m_id);
-- CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_zz_invd_bwh_item_wh_br_item ON uyumsoft.invd_bwh_item (whouse_id, branch_id, item_id);

-- 3) Paletin içeriği (tek seviye). ERP'deki palet içeriğiyle karşılaştırın.
SELECT d.package_detail_type, d.package_id AS alt_ambalaj, m2.package_no AS alt_ambalaj_no,
       d.item_id, d.qty, d.lot_id, d.color_id, d.quality_id
FROM uyumsoft.invd_package_m p
JOIN uyumsoft.invd_package_d d ON d.package_m_id = p.package_id
LEFT JOIN uyumsoft.invd_package_m m2 ON m2.package_id = d.package_id
WHERE p.package_no = 'BURAYA_PALET_BARKOD'
ORDER BY d.ctid;
