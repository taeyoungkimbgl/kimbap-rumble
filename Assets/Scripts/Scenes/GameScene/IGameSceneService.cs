using Scripts.Features.DataGateway.Data;

namespace Scripts.Scenes.GameScene
{
    public interface IGameSceneService
    {
        PlayerSettingsData StartupPlayerSettings { get; }
        void CreatePlayer();
        void CreateEnemies();
        void CreateMaps();
    }
}
