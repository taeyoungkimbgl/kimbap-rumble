using System.Collections.Generic;
using Mono.Data.Sqlite;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Writer
{
    public sealed class DiscoveredLocationWriter
    {
        [Inject] DataGatewayWriter _writer;

        public void Insert(DiscoveredLocationData data, SqliteTransaction transaction)
        {
            _writer.WriteSave("discovered_locations_sql.xml", "insert", "insert_or_ignore", new Dictionary<string, object>
            {
                ["@location_id"] = data.LocationId,
                ["@first_discovered_utc_seconds"] = data.FirstDiscoveredUtcSeconds
            }, transaction);
        }
    }
}
