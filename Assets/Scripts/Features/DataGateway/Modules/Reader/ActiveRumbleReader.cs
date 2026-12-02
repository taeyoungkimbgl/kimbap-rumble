using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Data.Sqlite;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class ActiveRumbleReader
    {
        [Inject] DataGatewayReader _reader;

        const string Catalog = "active_rumble_sql.xml";

        public bool UsesLegacySchema(SqliteTransaction transaction = null)
        {
            var row = _reader.ReadSave(Catalog, "uses_legacy_schema", transaction: transaction).Single();
            return Convert.ToInt64(row["uses_legacy_schema"]) != 0;
        }

        public ActiveRumbleData Read(SqliteTransaction transaction = null)
        {
            var rows = _reader.ReadSave(Catalog, "select_all", transaction: transaction);
            if (rows.Count == 0)
                return null;

            var row = rows[0];
            var rewards = rows.Select(value => value["reward_equipment_id"]).OfType<string>().ToArray();
            return ReadRecord(row, Guid.Parse((string)row["rumble_id"]), rewards,
                ReadOptionalInt64(row["received_utc_seconds"]), ReadOptionalInt64(row["album_photo_id"]));
        }

        public ActiveRumbleData ReadLegacy()
        {
            var row = _reader.ReadSave(Catalog, "select_legacy").SingleOrDefault();
            if (row == null)
                return null;

            var rewards = row["reward_equipment_id"] is string reward
                ? new[] { reward } : Array.Empty<string>();
            return ReadRecord(row, Guid.Empty, rewards);
        }

        public bool HasUnreceived(SqliteTransaction transaction)
        {
            return _reader.ReadSaveScalarLong(Catalog, "has_unreceived", transaction) != 0;
        }

        static long? ReadOptionalInt64(object value) =>
            value == DBNull.Value ? null : Convert.ToInt64(value);

        static ActiveRumbleData ReadRecord(Dictionary<string, object> row, Guid rumbleId,
            IReadOnlyList<string> rewards, long? receivedUtcSeconds = null, long? albumPhotoId = null)
        {
            return new ActiveRumbleData(
                rumbleId,
                Convert.ToInt64(row["started_utc_seconds"]),
                Convert.ToInt64(row["completes_utc_seconds"]),
                Convert.ToString(row["weapon_id"]),
                Convert.ToString(row["shield_id"]),
                Convert.ToString(row["accessory_id"]),
                Convert.ToString(row["location_id"]),
                Convert.ToString(row["photo_variant_id"]),
                rewards, receivedUtcSeconds, albumPhotoId);
        }
    }
}
