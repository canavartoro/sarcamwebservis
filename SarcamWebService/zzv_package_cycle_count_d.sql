DROP VIEW "uyumsoft"."zzv_package_cycle_count_d";

CREATE VIEW "uyumsoft"."zzv_package_cycle_count_d" AS SELECT d.package_cycle_count_d_id AS "PackageDId",
    d.package_no AS "PackageNo",
        CASE
            WHEN m.has_detail = 1 THEN 'Palet'::text
            ELSE 'Makara'::text
        END AS "Tip",
    count(*) AS "Adet",
    d.bwh_location_id AS "LocationId",
    m.package_id AS "PackageMId",
    COALESCE(sum(m2.gross_weight), sum(m.gross_weight)) AS "GrossWeight",
    COALESCE(sum(m2.net_weight), sum(m.net_weight)) AS "NetWeight",
    COALESCE(sum(m2.tare), sum(m.tare)) AS "Tare",
    COALESCE(sum(m2.qty), sum(m.qty)) AS "Qty",
    m.package_type_id,
    t.package_type_code AS "Note",
    d.package_cycle_count_m_id
   FROM zz_package_cycle_count_d d
     LEFT JOIN invd_package_m m ON d.package_no::text = m.package_no::text
     LEFT JOIN invd_package_d pd ON pd.package_m_id = m.package_id AND m.has_detail = 1
     LEFT JOIN invd_package_m m2 ON pd.package_id = m2.package_id
     LEFT JOIN invd_package_type t ON m.package_type_id = t.package_type_id
  GROUP BY d.package_cycle_count_d_id, d.package_no, d.bwh_location_id, m.has_detail, m.package_id, m.package_type_id, t.package_type_code;

ALTER TABLE "uyumsoft"."zzv_package_cycle_count_d" OWNER TO "uyum";