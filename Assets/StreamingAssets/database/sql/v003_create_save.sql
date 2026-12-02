CREATE TABLE save_metadata (
    singleton_id INTEGER PRIMARY KEY CHECK (singleton_id = 1),
    schema_version INTEGER NOT NULL,
    base_content_version INTEGER NOT NULL,
    clock_source TEXT NOT NULL CHECK (clock_source = 'google_ntp_v1'),
    created_utc_seconds INTEGER NOT NULL,
    updated_utc_seconds INTEGER NOT NULL,
    logical_utc_seconds INTEGER NOT NULL
);

CREATE TABLE player_settings (
    singleton_id INTEGER PRIMARY KEY CHECK (singleton_id = 1),
    mute INTEGER NOT NULL CHECK (mute IN (0, 1)),
    guide_completed INTEGER NOT NULL CHECK (guide_completed IN (0, 1)),
    window_mode TEXT NOT NULL CHECK (window_mode IN ('windowed', 'borderless')),
    window_width INTEGER NOT NULL CHECK (window_width BETWEEN 1 AND 2147483647),
    window_height INTEGER NOT NULL CHECK (window_height BETWEEN 1 AND 2147483647)
);

INSERT INTO player_settings (singleton_id, mute, guide_completed, window_mode, window_width, window_height)
VALUES (1, 0, 0, 'windowed', 1280, 720);

CREATE TABLE owned_equipment (
    equipment_id TEXT NOT NULL PRIMARY KEY,
    acquired_utc_seconds INTEGER NOT NULL
);

CREATE TABLE equipped_items (
    slot_type TEXT PRIMARY KEY CHECK (slot_type IN ('weapon', 'shield', 'accessory')),
    equipment_id TEXT NOT NULL UNIQUE,
    FOREIGN KEY (equipment_id) REFERENCES owned_equipment(equipment_id)
);

CREATE TABLE album_photos (
    photo_id INTEGER PRIMARY KEY AUTOINCREMENT,
    acquired_utc_seconds INTEGER NOT NULL,
    weapon_id TEXT NOT NULL,
    shield_id TEXT NOT NULL,
    accessory_id TEXT NOT NULL,
    location_id TEXT NOT NULL,
    photo_variant_id TEXT NOT NULL UNIQUE
);

CREATE TABLE discovered_locations (
    location_id TEXT NOT NULL PRIMARY KEY,
    first_discovered_utc_seconds INTEGER NOT NULL
);
