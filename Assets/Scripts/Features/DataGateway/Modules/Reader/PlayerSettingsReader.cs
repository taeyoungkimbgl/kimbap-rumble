using System;
using System.IO;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class PlayerSettingsReader
    {
        [Inject] DataGatewayReader _reader;

        public PlayerSettingsData Read()
        {
            var rows = _reader.ReadSave("player_settings_sql.xml", "select_all");
            if (rows.Count != 1)
            {
                throw new InvalidDataException("save.db must contain one valid player settings row.");
            }

            var row = rows[0];
            return new PlayerSettingsData(
                Convert.ToBoolean(row["mute"]),
                Convert.ToBoolean(row["guide_completed"]),
                Convert.ToString(row["window_mode"]),
                Convert.ToInt32(row["window_width"]),
                Convert.ToInt32(row["window_height"]));
        }
    }
}
