using Scripts.Features.DataGateway.Data;

namespace Scripts.Scenes.GameScene
{
    /// <summary>
    /// POCO Model
    /// </summary>
    public class GameSceneModel
    {
        public string Id { get; set; }
        internal PlayerSettingsData StartupPlayerSettings { get; set; }
        internal bool Mute { get; set; }
    }
}
