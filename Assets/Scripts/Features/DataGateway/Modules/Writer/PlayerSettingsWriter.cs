using System.Collections.Generic;
using Mono.Data.Sqlite;
using VContainer;

namespace Scripts.Features.DataGateway.Modules.Writer
{
    public sealed class PlayerSettingsWriter
    {
        [Inject] DataGatewayWriter _writer;

        public void UpdateMute(bool mute, SqliteTransaction transaction)
        {
            _writer.WriteSave("player_settings_sql.xml", "update", "update_mute",
                new Dictionary<string, object>
                {
                    ["@mute"] = mute ? 1 : 0
                }, transaction);
        }
    }
}
