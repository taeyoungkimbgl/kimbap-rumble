using System;
using System.Collections.Generic;
using System.Linq;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class LocationReader
    {
        [Inject] DataGatewayReader _reader;

        public IReadOnlyList<LocationData> ReadAll()
        {
            return _reader.ReadMaster("locations_sql.xml", "select_all").Select(Map).ToList();
        }

        public LocationData ReadById(string locationId)
        {
            var parameters = new Dictionary<string, object> { ["@location_id"] = locationId };
            return _reader.ReadMaster("locations_sql.xml", "select_by_id", parameters).Select(Map).Single();
        }

        static LocationData Map(IReadOnlyDictionary<string, object> row)
        {
            return new LocationData(
                Convert.ToString(row["location_id"]),
                Convert.ToString(row["internal_name"]),
                Convert.ToInt32(row["sort_order"]));
        }
    }
}
