CREATE TABLE album_photos_v2 (
    photo_id INTEGER PRIMARY KEY AUTOINCREMENT,
    acquired_utc_seconds INTEGER NOT NULL,
    weapon_id TEXT NOT NULL,
    shield_id TEXT NOT NULL,
    accessory_id TEXT NOT NULL,
    location_id TEXT NOT NULL,
    photo_variant_id TEXT NOT NULL UNIQUE
);

-- Preserve the first acquisition, its PhotoId and its recorded outfit.
INSERT INTO album_photos_v2 (
    photo_id, acquired_utc_seconds, weapon_id, shield_id,
    accessory_id, location_id, photo_variant_id
)
SELECT candidate.photo_id, candidate.acquired_utc_seconds, candidate.weapon_id,
       candidate.shield_id, candidate.accessory_id, candidate.location_id, candidate.photo_variant_id
FROM album_photos AS candidate
WHERE NOT EXISTS (
    SELECT 1 FROM album_photos AS earlier
    WHERE earlier.photo_variant_id = candidate.photo_variant_id
      AND (earlier.acquired_utc_seconds < candidate.acquired_utc_seconds
           OR (earlier.acquired_utc_seconds = candidate.acquired_utc_seconds
               AND earlier.photo_id < candidate.photo_id))
);

-- Do not reuse PhotoIds removed by the former capacity/expiry rule or by this migration.
INSERT INTO sqlite_sequence (name, seq)
SELECT 'album_photos_v2', seq FROM sqlite_sequence
WHERE name = 'album_photos'
  AND NOT EXISTS (SELECT 1 FROM sqlite_sequence WHERE name = 'album_photos_v2');

UPDATE sqlite_sequence
SET seq = MAX(seq, COALESCE((SELECT seq FROM sqlite_sequence WHERE name = 'album_photos'), 0))
WHERE name = 'album_photos_v2';

DROP TABLE album_photos;
ALTER TABLE album_photos_v2 RENAME TO album_photos;
UPDATE save_metadata SET schema_version = 2 WHERE singleton_id = 1;
