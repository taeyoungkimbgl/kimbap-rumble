using System;
using System.Collections.Generic;
using Mono.Data.Sqlite;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Writer
{
    public sealed class ActiveRumbleWriter
    {
        const string Catalog = "active_rumble_sql.xml";

        [Inject] DataGatewayWriter _writer;

        public void CreateTables(SqliteTransaction transaction)
        {
            _writer.WriteSave(Catalog, "insert", "create_tables", new Dictionary<string, object>(), transaction);
        }

        public void UpgradeLegacy(SqliteTransaction transaction)
        {
            _writer.WriteSave(Catalog, "update", "rename_legacy", new Dictionary<string, object>(), transaction);
            CreateTables(transaction);
            _writer.WriteSave(Catalog, "insert", "copy_legacy", new Dictionary<string, object>
            {
                ["@rumble_id"] = Guid.NewGuid().ToString("D")
            }, transaction);
        }

        public void Upsert(ActiveRumbleData data, SqliteTransaction transaction)
        {
            _writer.WriteSave(Catalog, "insert", "upsert", new Dictionary<string, object>
            {
                ["@rumble_id"] = data.RumbleId.ToString("D"),
                ["@started_utc_seconds"] = data.StartedUtcSeconds,
                ["@completes_utc_seconds"] = data.CompletesUtcSeconds,
                ["@weapon_id"] = data.WeaponId,
                ["@shield_id"] = data.ShieldId,
                ["@accessory_id"] = data.AccessoryId,
                ["@location_id"] = data.LocationId,
                ["@photo_variant_id"] = data.PhotoVariantId,
                ["@received_utc_seconds"] = data.ReceivedUtcSeconds,
                ["@album_photo_id"] = data.AlbumPhotoId
            }, transaction);

            _writer.WriteSave(Catalog, "delete", "delete_rewards", new Dictionary<string, object>(), transaction);
            for (var index = 0; index < data.RewardEquipmentIds.Count; index++)
            {
                _writer.WriteSave(Catalog, "insert", "insert_reward", new Dictionary<string, object>
                {
                    ["@reward_order"] = index,
                    ["@equipment_id"] = data.RewardEquipmentIds[index]
                }, transaction);
            }
        }

        public bool ShortenCompletion(Guid rumbleId, long completesUtcSeconds, SqliteTransaction transaction)
        {
            return _writer.WriteSave(Catalog, "update", "shorten_completion", new Dictionary<string, object>
            {
                ["@rumble_id"] = rumbleId.ToString("D"),
                ["@completes_utc_seconds"] = completesUtcSeconds
            }, transaction) == 1;
        }

        public void MarkReceived(Guid rumbleId, long receivedUtcSeconds, long photoId, SqliteTransaction transaction)
        {
            var updated = _writer.WriteSave(Catalog, "update", "mark_received", new Dictionary<string, object>
            {
                ["@rumble_id"] = rumbleId.ToString("D"),
                ["@received_utc_seconds"] = receivedUtcSeconds,
                ["@album_photo_id"] = photoId
            }, transaction);
            if (updated != 1)
                throw new DataGatewayException("Could not mark the requested Rumble as received.", null);
        }
    }
}
