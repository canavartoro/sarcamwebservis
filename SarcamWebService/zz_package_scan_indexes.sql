-- Ambalaj okutma (transfer / ambalaj yapma) için veritabanı kontrolleri.
-- Her komutu tek başına çalıştırın: CREATE INDEX CONCURRENTLY transaction bloğu içinde çalışmaz.

-- 1) invd_package_m üzerinde package_no ile başlayan bir index var mı?
--    Sonuçta indexdef "(package_no" ile başlayan bir satır görüyorsanız 2. adımı ATLAYIN.
SELECT indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'uyumsoft'
  AND tablename = 'invd_package_m';

-- 2) Yoksa oluşturun. Okutmadaki tüm sorgular (ERP, zz_sp_quality_re_control_get ve
--    SarcamWebService'in yeni doğrudan okuması) package_no = ... ile arıyor.
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_zz_invd_package_m_package_no
    ON uyumsoft.invd_package_m (package_no);

-- 3) Doğrulama: gerçek bir barkodla "Index Scan" görmelisiniz.
EXPLAIN (ANALYZE, BUFFERS)
SELECT package_id FROM uyumsoft.invd_package_m WHERE package_no = 'BURAYA_BARKOD';

-- 4) SarcamWebService'in yeni doğrudan okuma sorgusu (PackageFastLookup.TryGetPackageMInfo).
--    Gerçek barkod / depo / işyeri ile çalıştırın: hata vermemeli, 1 satır dönmeli,
--    kodlar ERP ekranındakiyle aynı olmalı. Planda "Index Scan" görmelisiniz.
EXPLAIN (ANALYZE, BUFFERS)
SELECT p.package_id, p.package_no, p.qty, p.unit_id, p.item_id, p.co_id, p.branch_id,
       p.lot_id, l.lot_code,
       p.color_id, c.color_code,
       p.quality_id, q.quality_code,
       p.item_attribute1_id, a1.item_attribute_code AS item_attribute1_code,
       p.item_attribute2_id, a2.item_attribute_code AS item_attribute2_code,
       p.item_attribute3_id, a3.item_attribute_code AS item_attribute3_code,
       p.has_detail, p.revort, p.package_type_id, p.free_prm_m_id,
       p.gross_weight, p.net_weight, p.qty_free_prm, p.qty_free_sec,
       EXISTS (SELECT 1 FROM uyumsoft.invd_branch_item bi
               WHERE bi.co_id = p.co_id AND bi.branch_id = p.branch_id AND bi.item_id = p.item_id) AS has_branch_item
FROM uyumsoft.invd_package_m p
LEFT JOIN uyumsoft.invd_lot l ON l.lot_id = p.lot_id
LEFT JOIN uyumsoft.invd_color c ON c.color_id = p.color_id
LEFT JOIN uyumsoft.invd_quality q ON q.quality_id = p.quality_id
LEFT JOIN uyumsoft.invd_item_attribute a1 ON a1.item_attribute_id = p.item_attribute1_id
LEFT JOIN uyumsoft.invd_item_attribute a2 ON a2.item_attribute_id = p.item_attribute2_id
LEFT JOIN uyumsoft.invd_item_attribute a3 ON a3.item_attribute_id = p.item_attribute3_id
WHERE p.package_no = 'BURAYA_BARKOD'
  AND p.whouse_id = 0      -- depo id
  AND p.input_output = 1
  AND p.branch_id = 0      -- işyeri id
LIMIT 1;

-- 5) MUSTERI_KONTROL kapalı olduğu için okutmada kullanılmayan index (isteğe bağlı kaldırma):
-- DROP INDEX CONCURRENTLY uyumsoft.idx_invt_package_tra_d_pkgm_cdate;
