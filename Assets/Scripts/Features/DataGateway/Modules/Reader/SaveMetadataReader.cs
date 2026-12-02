using System;
using System.Linq;
using Mono.Data.Sqlite;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class SaveMetadataReader
    {
        [Inject] DataGatewayReader _reader;

        public SaveMetadataData Read(SqliteTransaction transaction = null)
        {
            var row = _reader.ReadSave("save_metadata_sql.xml", "select_all", transaction: transaction).Single();
            return new SaveMetadataData(
                Convert.ToInt32(row["schema_version"]),
                Convert.ToInt32(row["base_content_version"]),
                row.TryGetValue("clock_source", out var clockSource) ? clockSource as string : null,
                Convert.ToInt64(row["created_utc_seconds"]),
                Convert.ToInt64(row["updated_utc_seconds"]),
                Convert.ToInt64(row["logical_utc_seconds"]));
        }
    }
}
