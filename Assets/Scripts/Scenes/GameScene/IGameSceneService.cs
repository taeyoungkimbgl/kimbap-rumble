using Scripts.Features.DataGateway.Data;

namespace Scripts.Scenes.GameScene
{
    public interface IGameSceneService
    {
        PlayerSettingsData StartupPlayerSettings { get; }
        bool Mute { get; }
        void SetMute(bool mute);
        void CreatePlayer();
        void CreateEnemies();
        void CreateMaps();
    }
}
