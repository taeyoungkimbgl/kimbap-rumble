using System.Collections.Generic;
using Mono.Data.Sqlite;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Writer
{
    public sealed class OwnedEquipmentWriter
    {
        [Inject] DataGatewayWriter _writer;

        public void Insert(OwnedEquipmentData data, SqliteTransaction transaction)
        {
            _writer.WriteSave("owned_equipment_sql.xml", "insert", "insert_or_ignore", new Dictionary<string, object>
            {
                ["@equipment_id"] = data.EquipmentId,
                ["@acquired_utc_seconds"] = data.AcquiredUtcSeconds
            }, transaction);
        }
    }
}
