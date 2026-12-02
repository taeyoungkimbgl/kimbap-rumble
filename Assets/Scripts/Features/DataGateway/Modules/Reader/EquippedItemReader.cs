using System;
using System.Collections.Generic;
using System.Linq;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class EquippedItemReader
    {
        [Inject] DataGatewayReader _reader;

        public IReadOnlyList<EquippedItemData> ReadAll()
        {
            return _reader.ReadSave("equipped_items_sql.xml", "select_all")
                .Select(row => new EquippedItemData(
                    Convert.ToString(row["slot_type"]),
                    Convert.ToString(row["equipment_id"])))
                .ToList();
        }
    }
}
