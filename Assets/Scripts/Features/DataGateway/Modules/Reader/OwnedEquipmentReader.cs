using System;
using System.Collections.Generic;
using System.Linq;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class OwnedEquipmentReader
    {
        [Inject] DataGatewayReader _reader;

        public IReadOnlyList<OwnedEquipmentData> ReadAll()
        {
            return _reader.ReadSave("owned_equipment_sql.xml", "select_all")
                .Select(row => new OwnedEquipmentData(
                    Convert.ToString(row["equipment_id"]),
                    Convert.ToInt64(row["acquired_utc_seconds"])))
                .ToList();
        }
    }
}
