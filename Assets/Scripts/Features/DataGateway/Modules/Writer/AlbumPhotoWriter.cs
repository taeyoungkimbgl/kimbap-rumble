using System.Collections.Generic;
using Mono.Data.Sqlite;
using VContainer;
using Scripts.Features.DataGateway.Data;
using Scripts.Features.DataGateway.Modules.Reader;

namespace Scripts.Features.DataGateway.Modules.Writer
{
    public sealed class AlbumPhotoWriter
    {
        [Inject] DataGatewayWriter _writer;
        [Inject] DataGatewayReader _reader;

        public long Insert(AlbumPhotoData data, SqliteTransaction transaction)
        {
            var parameters = new Dictionary<string, object>
            {
                ["@acquired_utc_seconds"] = data.AcquiredUtcSeconds,
                ["@weapon_id"] = data.WeaponId,
                ["@shield_id"] = data.ShieldId,
                ["@accessory_id"] = data.AccessoryId,
                ["@location_id"] = data.LocationId,
                ["@photo_variant_id"] = data.PhotoVariantId
            };
            _writer.WriteSave("album_photos_sql.xml", "insert", "insert_first", parameters, transaction);
            return _reader.ReadSaveScalarLong("album_photos_sql.xml", "select_id_by_variant",
                transaction, new Dictionary<string, object> { ["@photo_variant_id"] = data.PhotoVariantId });
        }
    }
}
