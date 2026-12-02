using System;
using System.Collections.Generic;
using System.Linq;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class EquipmentSpeedReader
    {
        [Inject] DataGatewayReader _reader;

        public IReadOnlyList<EquipmentSpeedData> ReadAll()
        {
            return _reader.ReadMaster("equipment_speed_sql.xml", "select_all")
                .Select(row => new EquipmentSpeedData(
                    Convert.ToString(row["equipment_id"]),
                    Convert.ToDouble(row["reduction_ratio"])))
                .ToList();
        }
    }
}
