-- =====================================================================================
-- zz_sp_quality_re_control_get optimizasyonu
-- Ölçüm: '261104701', status 4 (Ambalaj Transfer) -> 235 ms, 21.879 sayfa (~170 MB) okuma.
-- Her bölümü sırayla, tek tek çalıştırın.
-- =====================================================================================


-- -------------------------------------------------------------------------------------
-- 1) TEŞHİS: fonksiyonun içindeki şüpheli sorgular (auto_explain yerine tek tek).
--    "Seq Scan" ve yüksek "Buffers" görülen sorgu(lar) yavaşlığın kaynağıdır.
-- -------------------------------------------------------------------------------------

-- 1a) Açık SKK emri (OR iki farklı kolonda -> iki kolonda da index yoksa tam tarama)
EXPLAIN (ANALYZE, BUFFERS)
SELECT lqm.id FROM uyumsoft.qltt_lqc_master lqm
WHERE (lqm.zz_package_id = (SELECT package_id FROM uyumsoft.invd_package_m WHERE package_no = '261104701')
    OR lqm.package_id    = (SELECT package_id FROM uyumsoft.invd_package_m WHERE package_no = '261104701'))
  AND lqm.measurement_ok = 0 AND lqm.open_close = 1
ORDER BY lqm.id DESC LIMIT 1;

-- 1b) SKK emri sayısı (aynı OR)
EXPLAIN (ANALYZE, BUFFERS)
SELECT COUNT(lqm.zz_package_id) FROM uyumsoft.qltt_lqc_master lqm
WHERE lqm.zz_package_id = (SELECT package_id FROM uyumsoft.invd_package_m WHERE package_no = '261104701')
   OR lqm.package_id    = (SELECT package_id FROM uyumsoft.invd_package_m WHERE package_no = '261104701');

-- 1c) GKK sonucu (qltt_iqc_result.source_m_id index'i yoksa tam tarama)
EXPLAIN (ANALYZE, BUFFERS)
SELECT COALESCE(it.zz_is_use_quality, 0), COALESCE(ir.measurement_ok, 0)
FROM uyumsoft.invd_package_m pm
LEFT JOIN uyumsoft.invd_item it ON it.item_id = pm.item_id
LEFT JOIN uyumsoft.invd_supply_type sb ON it.supply_type_id = sb.supply_type_id
LEFT JOIN uyumsoft.qltt_iqc_result ir ON ir.source_m_id = pm.worder_m_id
WHERE pm.package_no = '261104701' AND it.zz_is_use_quality = 1 AND sb.supply_type_code = 'SATINALMA'
ORDER BY ir.iqc_result_id DESC LIMIT 1;

-- 1d) İşyeri stok kartı (mevcut ix_un_branch_item index'i branch_id ile başlıyor; item_id tek başına kullanamaz)
EXPLAIN (ANALYZE, BUFFERS)
SELECT islot_exp_date_mondatory FROM uyumsoft.invd_branch_item
WHERE item_id = (SELECT item_id FROM uyumsoft.invd_package_m WHERE package_no = '261104701');

-- 1e) FIFO (yalnızca use_fifo_for_transfer = 1 ve islot_exp_date_mondatory = 1 ise çalışır)
EXPLAIN (ANALYZE, BUFFERS)
SELECT pm.package_no, lot.end_date
FROM uyumsoft.invd_package_m pm
LEFT JOIN uyumsoft.invd_lot lot ON lot.lot_id = pm.lot_id
WHERE pm.input_output = 1 AND pm.revort = 0
  AND pm.whouse_id = (SELECT whouse_id FROM uyumsoft.invd_package_m WHERE package_no = '261104701')
  AND pm.item_id   = (SELECT item_id   FROM uyumsoft.invd_package_m WHERE package_no = '261104701')
ORDER BY lot.end_date ASC LIMIT 1;

-- 1f) Mevcut index'ler
SELECT tablename, indexname, indexdef FROM pg_indexes
WHERE schemaname = 'uyumsoft'
  AND tablename IN ('qltt_lqc_master', 'qltt_iqc_result', 'invd_branch_item', 'invd_package_m')
ORDER BY tablename, indexname;


-- -------------------------------------------------------------------------------------
-- 2) INDEX'LER: 1f çıktısında aynı kolonla BAŞLAYAN bir index varsa o satırı atlayın.
--    CONCURRENTLY: tabloyu kilitlemez, transaction içinde çalışmaz, tek tek çalıştırın.
-- -------------------------------------------------------------------------------------

CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_zz_qltt_lqc_master_zz_package_id
    ON uyumsoft.qltt_lqc_master (zz_package_id);

CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_zz_qltt_lqc_master_package_id
    ON uyumsoft.qltt_lqc_master (package_id);

CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_zz_qltt_iqc_result_source_m_id
    ON uyumsoft.qltt_iqc_result (source_m_id, iqc_result_id DESC);

CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_zz_invd_branch_item_item_id
    ON uyumsoft.invd_branch_item (item_id);

-- FIFO kontrolü kullanılıyorsa (zzzt_terminal_parameters.use_fifo_for_transfer = 1):
CREATE INDEX CONCURRENTLY IF NOT EXISTS idx_zz_invd_package_m_fifo
    ON uyumsoft.invd_package_m (item_id, whouse_id)
    WHERE input_output = 1 AND revort = 0;


-- -------------------------------------------------------------------------------------
-- 3) FONKSİYON: aynı imza, aynı sonuçlar. Değişiklikler "OPT:" ile işaretli.
--    OPT-1: SKK emri sorguları yalnızca kullanıldıkları status 1 ve 3'te çalışır
--           (transfer = status 4 artık bu iki sorguyu hiç çalıştırmaz).
--    OPT-2: FIFO parametreleri yalnızca kullanıldıkları status 4'te okunur.
--    OPT-3: Tedarik tipi ve GKK sorguları kaldırıldı: sonuçları yalnızca yorum satırına
--           alınmış (RAISE edilmeyen) kontrollerde kullanılıyordu, fonksiyonun sonucunu
--           etkilemiyordu. Kontroller tekrar açılacaksa bu iki sorgu da geri açılmalı.
--    OPT-4: Ambalaj satırı bir kez okunur; FIFO karşılaştırmasındaki tekrar sorgu yerine
--           baştaki SonTarihParti kullanılır (aynı satırın aynı kolonu).
-- -------------------------------------------------------------------------------------

CREATE OR REPLACE FUNCTION uyumsoft.zz_sp_quality_re_control_get(packageno character varying, status integer)
 RETURNS TABLE(id integer, barcode character varying)
 LANGUAGE plpgsql
AS $function$
 DECLARE
   PackageId         INTEGER DEFAULT 0;
   PackgNo           VARCHAR DEFAULT '';
   ItemId            INTEGER DEFAULT 0;
   WhouseId          INTEGER;
   InputOutput       INTEGER;
   HasDetail         INTEGER;
   Revrt             INTEGER;
   ZZStatus          INTEGER;
   ZZKStatus         INTEGER;
   ZZKStatusTnm      VARCHAR(20);
   KontrolEden       VARCHAR;
   KontrolTarih      DATE;
   KontrolDurum      VARCHAR;
   Aciklama          VARCHAR;
   UrtPersonel       VARCHAR;
   PackageMId        VARCHAR DEFAULT '';
   LqmId             INTEGER;
   LqmQty            INTEGER;
   Mesaj1            VARCHAR DEFAULT '';
   Mesaj             VARCHAR DEFAULT '';
   PartiNo           VARCHAR DEFAULT '';
   SonTarihParti     DATE;
   FIFOAna           INTEGER DEFAULT 0;
   FIFOStok          INTEGER DEFAULT 0;
   EnErkenBarkod     VARCHAR DEFAULT '';
   EnErkenTarih      DATE;
   StokKodu          VARCHAR DEFAULT '';
   TedarikTipi       VARCHAR DEFAULT '';
   KaliteKontrolY    INTEGER;
   OlcumlerTmm       INTEGER;

/*Fonksiyona gelen değer:
uyumsoft.zz_sp_quality_re_control_get (packageno varchar, status integer)
status ==> 1:Yeniden Kontrol; 2:Numune Alma; 3:Kalite Kontrol; 4:Ambalaj Transfer

Aşağıdaki IF bloklarındaki kontroller hata üretmez ise "zz_create_lqcorder_for_packagebreak" fonksiyonuna gidilir
*/

 BEGIN

   -- Ambalaj Barkod ve Lot bilgileri toplanıyor
   SELECT
      pm.package_id, pm.package_no, pm.whouse_id, pm.input_output, pm.has_detail, pm.revort,
      pm.zz_status, pm.zz_kstatus, pm.item_id, lt.lot_code, lt.end_date
   INTO
      PackageId, PackgNo, WhouseId, InputOutput, HasDetail, Revrt,
      ZZStatus, ZZKStatus, ItemId, PartiNo, SonTarihParti
   FROM invd_package_m  pm
   LEFT JOIN invd_lot   lt ON lt.lot_id = pm.lot_id
   WHERE package_no = packageno;

   ZZKStatusTnm :=   CASE ZZKStatus
                        WHEN 11 THEN 'Onay'
                        WHEN 12 THEN 'Şartlı Kabul'
                        WHEN 13 THEN 'Ret'
                        WHEN 14 THEN 'Bekliyor'
                     END;

   -- OPT-3: Tedarik tipi sorgusu kaldırıldı (TedarikTipi/StokKodu yalnızca yorumdaki kontrolde kullanılıyordu).
   /*SELECT sb.supply_type_code, it.item_code
   INTO TedarikTipi, StokKodu
   FROM invd_package_m        pm
   LEFT JOIN invd_item        it ON it.item_id = pm.item_id
   LEFT JOIN invd_supply_type sb ON it.supply_type_id = sb.supply_type_id
   WHERE package_no = packageno;*/

   -- OPT-3: GKK sorgusu kaldırıldı (OlcumlerTmm yalnızca RAISE edilmeyen transfer kontrolünde kullanılıyordu).
   /*SELECT COALESCE(it.zz_is_use_quality, 0), COALESCE(ir.measurement_ok, 0)
   INTO KaliteKontrolY, OlcumlerTmm
   FROM invd_package_m        pm
   LEFT JOIN invd_item        it ON it.item_id = pm.item_id
   LEFT JOIN invd_supply_type sb ON it.supply_type_id = sb.supply_type_id
   LEFT JOIN qltt_iqc_result  ir ON ir.source_m_id = pm.worder_m_id
   WHERE package_no = packageno
      AND it.zz_is_use_quality = 1
      AND sb.supply_type_code = 'SATINALMA'
   ORDER BY ir.iqc_result_id DESC
   LIMIT 1;*/

   -- OPT-1: SKK emri bilgileri yalnızca Yeniden Kontrol (1) ve Son Kalite Kontrol (3) için gerekli.
   IF (status IN (1, 3)) THEN
      -- "Ölçümleri yapılmamış" ve "Açık" SKK Emri var mı kontrol ediyoruz
      SELECT lqm.id INTO LqmId
      FROM qltt_lqc_master lqm
      WHERE
         (lqm.zz_package_id = PackageId OR lqm.package_id = PackageId)
         AND lqm.measurement_ok = 0
         AND lqm.open_close = 1
      ORDER BY lqm.id DESC
      LIMIT 1;

      -- Ambalaja ait Toplam SKK Emri sayısı
      SELECT COUNT(lqm.zz_package_id)  INTO LqmQty
      FROM qltt_lqc_master lqm
      WHERE
         lqm.zz_package_id = PackageId
         OR lqm.package_id = PackageId;
   END IF;



   /* YENİDEN KONTROL */
   IF (status = 1) THEN
      IF Revrt = 1 THEN
         RETURN QUERY SELECT 0, 'Ambalaj Çözülmüştür, Yeniden Kontrol İşlemi Yapılamaz!'::VARCHAR;
         RETURN;
      END IF;

      -- Açık SKK Emri var ise hata patlat
      IF (LqmId > 0  OR LqmId IS NOT NULL) THEN
         RETURN QUERY SELECT 0, 'Okutulan Barkod için açık SKK Emri vardır!'::VARCHAR;
         RETURN;
      END IF;
   END IF;



   /* NUMUNE ALMA */
   IF (status = 2) THEN
      IF Revrt = 1 THEN
         RETURN QUERY SELECT 0, 'Ambalaj Çözülmüştür, Numune Alma İşlemi Yapılamaz!'::VARCHAR;
         RETURN;
      END IF;
   END IF;



   /* SON KALİTE KONTROL */
   IF (status = 3) THEN
      IF Revrt = 1 THEN
         RETURN QUERY SELECT 0, 'Ambalaj Çözülmüştür, Kalite Kontrol İşlemi Yapılamaz!'::VARCHAR;
         RETURN;
      END IF;

      SELECT zqc.package_m_id
      INTO PackageMId
      FROM zzzt_zz_quality_control zqc
      WHERE zqc.package_m_id = PackageId   -- OPT-4: aynı ambalaj id'si, tekrar aramaya gerek yok
      LIMIT 1;

      SELECT
         usr.us_name || ' ' || usr.us_surname,
         lqr.create_date,
         lqr.description4, -- "ONAY/RET AÇIKLAMA"
         ars.ar_reason_code, --"ONAY/RET KODU"
         emp.emp_name||' '||emp.emp_surname --"ÜRETEN PERSONEL"
      INTO KontrolEden, KontrolTarih, Aciklama, KontrolDurum, UrtPersonel
      FROM qltt_lqc_result                lqr -- SON KALİTE KONTROL ONAYI
      LEFT JOIN qltt_lqc_result_package   lqp ON lqp.lqc_result_id = lqr.lqc_result_id
      LEFT JOIN invd_package_m            pm1 ON pm1.package_id = COALESCE(lqr.package_id, lqp.package_m_id)
      LEFT JOIN qltd_ar_reasons           ars ON ars.ar_reason_id = lqr.ar_reason_id
      LEFT JOIN users                     usr ON usr.us_id = lqr.control_user_id
      LEFT JOIN prdt_worder_ac_op         wao ON wao.worder_m_id = pm1.worder_m_id and wao.worder_ac_op_id = pm1.source_d_id
      LEFT JOIN prdd_employee             emp ON emp.prd_employee_id = wao.prd_employee_id
      WHERE
         pm1.package_no = packageno
      ORDER BY lqr.lqc_result_id DESC
      LIMIT 1;

      -- kontrolden geçmemiş SKK Emri var
      IF (LqmQty > 1 AND LqmId > 0) THEN
         Mesaj1 := 'Okutulan barkodun son kalite kontrolü tamamlanmıştır. Ölçümü tamamlanmamış ' ||
                   'kalite kontrol emrini görüntülemek için büyüteçe dokunun...' || chr(10);
         RETURN QUERY SELECT 0, Mesaj1::VARCHAR;
         RETURN;

      -- Açık SKK Emri yok
      ELSIF (LqmQty > 1 AND (LqmId = 0  OR LqmId IS NULL OR NOT FOUND)) THEN
         Mesaj1 :=   'Okutulan barkodun son kalite kontrolü tamamlanmıştır ve açık emir kaydı yoktur! ' ||
                     'Yeniden Kalite Kontrol işlemi gerekiyorsa öncelikle yeniden kontrol kaydı oluşturun...' || chr(10);

      -- İlave koşul: SKK Emri yok
      ELSIF (LqmQty = 0) THEN
         Mesaj1 := 'Okutulan Barkoda ait Son Kalite Kontrol Emri yoktur!';
      END IF;

      -- Açık ve Ölçümleri Tamamlanmamış SKK Emri var ise devam eder
      IF (LqmId > 0) THEN
         RETURN QUERY SELECT 1, ''::VARCHAR;
         RETURN;
      END IF;

      IF (Mesaj1 IS NOT NULL OR Mesaj1 <> '') THEN
         Mesaj := CONCAT(
            'Kontrol Tarihi: ',  TO_CHAR(KontrolTarih, 'DD ""TMMonth"" YYYY'),  chr(10),
            'Kontrol Eden: ',    KontrolEden,   chr(10),
            'Kontrol Sonucu: ',   KontrolDurum,  chr(10),
            'Üreten Personel: ', UrtPersonel,   chr(10),
            'Açıklama: ',        Aciklama
         );
         Mesaj := CONCAT(Mesaj1, chr(10), Mesaj);
         RETURN QUERY SELECT 0, Mesaj::VARCHAR;
         RETURN;
      END IF;

      RETURN QUERY SELECT 1, ''::VARCHAR;
      RETURN;
   END IF;


   /* AMBALAJ-PALET TRANSFER */
   IF (status = 4) THEN
      -- (Son Kalite Kontrol ve Giriş Kalite Kontrol transfer kontrolleri orijinalde de
      --  RAISE edilmiyordu; sonucu etkilemedikleri için burada yer almıyorlar.)

      -- Lot tarihi geçen barkodar transfer edilemez
      IF (SonTarihParti < CURRENT_DATE) THEN
         Mesaj := CONCAT(
            'PARTİ TARİHİ GEÇMİŞ!', chr(10),
            'Okutulan Barkod partisine ait son tüketim tarihi geçmiştir.', chr(10),
            'Transfer işlemine devam edilemez!!', chr(10),
            'Barkod: ', Packageno, '  Parti No: ', PartiNo
         );
         RAISE EXCEPTION '%', Mesaj;
      END IF;

      -- OPT-2: FIFO parametreleri yalnızca transferde okunur.
      -- El Terminali Ana Parametre
      SELECT use_fifo_for_transfer
      INTO FIFOAna
      FROM zzzt_terminal_parameters;

      IF (FIFOAna = 1) THEN
         -- Parti Girişinde Son Kullanım Tarihi Zorunlu
         SELECT islot_exp_date_mondatory
         INTO FIFOStok
         FROM invd_branch_item
         WHERE item_id = ItemId;
      END IF;

      -- FIFO Kontrolü
      IF (FIFOAna = 1 AND FIFOStok = 1) THEN
         SELECT pm.package_no, lot.end_date
         INTO EnErkenBarkod, EnErkenTarih
         FROM invd_package_m         pm
         LEFT JOIN invd_lot         lot ON lot.lot_id = pm.lot_id
         WHERE
            pm.input_output = 1
            AND pm.revort = 0
            AND pm.whouse_id = WhouseId -- Aynı depo
            AND pm.item_id = ItemId     -- Aynı stok kodu
         ORDER BY lot.end_date ASC      -- En eski tarihi bulmak için sıralama
         LIMIT 1;

         -- OPT-4: okutulan ambalajın lot tarihi baştaki sorgudan (SonTarihParti) geliyor.
         IF SonTarihParti > EnErkenTarih THEN
            Mesaj := CONCAT(
               'FIFO Kontrolü...!', chr(10),
               'Aynı stok koduna ait daha erken tarihli parti ve tüketim tarihine sahip başka bir barkod bulundu. ',
               'Transfer işlemine devam edilemez.', chr(10),
               'Uygun Barkod: ', EnErkenBarkod, chr(10),
               'Barkod Son Tüketim Tarihi: ', TO_CHAR(EnErkenTarih,'DD.MM.YYYY')
            );
            RAISE EXCEPTION '%', Mesaj;
         END IF;
      END IF;
   END IF;

   -- Üstteki kontroller hata üretmez ise aşağıdaki sonuç döner.
   -- El Terminali "YENİDEN KONTROL" işleminde "zz_create_lqcorder_for_packagebreak" fonksiyonuna gidilir
   RETURN QUERY SELECT PackageId as id, PackgNo as barcode;
 END;
$function$;


-- -------------------------------------------------------------------------------------
-- 4) DOĞRULAMA: aynı barkodla tekrar ölçün (önce 235 ms / 21.879 sayfa idi).
-- -------------------------------------------------------------------------------------
EXPLAIN (ANALYZE, BUFFERS)
SELECT * FROM uyumsoft.zz_sp_quality_re_control_get('261104701', 4);
