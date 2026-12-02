using Scripts.Features.DataGateway.Data;

namespace Scripts.Scenes.SystemScene
{
    public class SystemSceneModel
    {
        public string Id { get; set; }
        internal PlayerSettingsData StartupPlayerSettings { get; set; }
    }

    public enum OnlineTimeStatus
    {
        Unconfirmed,
        Checking,
        Confirmed
    }
}
