using System;
using System.Collections.Generic;
using System.Linq;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class PhotoDefaultEquipmentReader
    {
        [Inject] DataGatewayReader _reader;

        public IReadOnlyList<PhotoDefaultEquipmentData> ReadAll()
        {
            return _reader.ReadMaster("photo_default_equipment_sql.xml", "select_all")
                .Select(row => new PhotoDefaultEquipmentData(
                    Convert.ToString(row["slot_type"]),
                    Convert.ToString(row["equipment_id"])))
                .ToList();
        }
    }
}
