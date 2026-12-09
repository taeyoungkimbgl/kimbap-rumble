using Scripts.Features.Dev;
using Scripts.Features.GameAudio;
using Scripts.Features.GameSettings;
using Scripts.Features.Header;
using Scripts.Features.ResultScreen;
using Scripts.Features.PhotoDetailScreen;
using Scripts.Features.AlbumScreen;
using Scripts.Features.Footer;
using Scripts.Features.HomeScreen;
using Scripts.Features.InventoryScreen;
using Scripts.Features.Rumble;
using Scripts.Features.RewardReceipt;
using Scripts.Features.PhotoComposition;
using Scripts.Scenes.GameScene.StateMachine;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.GameScene
{
    public class GameSceneInstaller : LifetimeScope
    {
        [SerializeField] GameSceneView _view;
        [SerializeField] HomeScreenView _homeScreenView;
        [SerializeField] InventoryScreenView _inventoryScreenView;
        [SerializeField] AlbumScreenView _albumScreenView;
        [SerializeField] PhotoDetailScreenView _photoDetailScreenView;
        [SerializeField] ResultScreenView _resultScreenView;
        [SerializeField] HeaderView _headerView;
        [SerializeField] FooterView _footerView;
        [SerializeField] DevView _devView;
        [SerializeField] GameAudioView _gameAudioView;

        protected override void Configure(IContainerBuilder builder)
        {
            StateMachineInstaller.Register(builder);
            GameSettingsInstaller.Register(builder);
            GameAudioInstaller.Register(builder, _gameAudioView);
            DevInstaller.Register(builder, _devView);
            HeaderInstaller.Register(builder, _headerView);
            FooterInstaller.Register(builder, _footerView);
            RumbleInstaller.Register(builder);
            RewardReceiptInstaller.Register(builder);
            PhotoCompositionInstaller.Register(builder);
            HomeScreenInstaller.Register(builder, _homeScreenView);
            InventoryScreenInstaller.Register(builder, _inventoryScreenView);
            AlbumScreenInstaller.Register(builder, _albumScreenView);
            PhotoDetailScreenInstaller.Register(builder, _photoDetailScreenView);
            ResultScreenInstaller.Register(builder, _resultScreenView);

            builder.Register<IGameSceneService, GameSceneServiceImpl>(Lifetime.Singleton);

            builder.RegisterComponent(_view);
            builder.Register<GameSceneModel>(Lifetime.Singleton);
            builder.RegisterEntryPoint<GameScenePresenter>();
        }
    }
}
