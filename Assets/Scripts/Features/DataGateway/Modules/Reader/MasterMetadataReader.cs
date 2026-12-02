using System;
using System.Linq;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class MasterMetadataReader
    {
        [Inject] DataGatewayReader _reader;

        public MasterMetadataData Read()
        {
            var row = _reader.ReadMaster("master_metadata_sql.xml", "select_all").Single();
            return new MasterMetadataData(
                Convert.ToString(row["pack_id"]),
                Convert.ToInt32(row["schema_version"]),
                Convert.ToInt32(row["content_version"]));
        }
    }
}
