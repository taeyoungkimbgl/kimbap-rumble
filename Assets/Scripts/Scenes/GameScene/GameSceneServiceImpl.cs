using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Scenes.GameScene
{
    public class GameSceneServiceImpl : IGameSceneService
    {
        [Inject] GameSceneModel _model;

        public PlayerSettingsData StartupPlayerSettings => _model.StartupPlayerSettings;

        public void CreatePlayer()
        {

        }

        public void CreateEnemies()
        {

        }

        public void CreateMaps()
        {

        }
    }
}
