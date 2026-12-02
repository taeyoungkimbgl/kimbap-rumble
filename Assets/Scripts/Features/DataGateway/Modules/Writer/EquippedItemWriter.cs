using System.Collections.Generic;
using Mono.Data.Sqlite;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Writer
{
    public sealed class EquippedItemWriter
    {
        [Inject] DataGatewayWriter _writer;

        public bool Upsert(EquippedItemData data, SqliteTransaction transaction)
        {
            return _writer.WriteSave("equipped_items_sql.xml", "insert", "upsert", new Dictionary<string, object>
            {
                ["@slot_type"] = data.SlotType,
                ["@equipment_id"] = data.EquipmentId
            }, transaction) != 0;
        }
    }
}
