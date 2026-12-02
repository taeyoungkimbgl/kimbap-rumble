using Scripts.Features.DataGateway.Data;
using UnityEngine;

namespace Scripts.Scenes.GameScene
{
    public interface IGameSceneService
    {
        PlayerSettingsData StartupPlayerSettings { get; }
        bool Mute { get; }
        void SetMute(bool mute);
        Texture2D AcquirePhoto(string photoVariantId);
        void ReleasePhoto(string photoVariantId);
        void CreatePlayer();
        void CreateEnemies();
        void CreateMaps();
    }
}
