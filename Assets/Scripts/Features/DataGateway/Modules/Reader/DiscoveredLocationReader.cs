using System;
using System.Collections.Generic;
using System.Linq;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class DiscoveredLocationReader
    {
        [Inject] DataGatewayReader _reader;

        public IReadOnlyList<DiscoveredLocationData> ReadAll()
        {
            return _reader.ReadSave("discovered_locations_sql.xml", "select_all")
                .Select(row => new DiscoveredLocationData(
                    Convert.ToString(row["location_id"]),
                    Convert.ToInt64(row["first_discovered_utc_seconds"])))
                .ToList();
        }
    }
}
