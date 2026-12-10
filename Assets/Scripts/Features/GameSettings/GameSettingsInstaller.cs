using VContainer;
using VContainer.Unity;

namespace Scripts.Features.GameSettings
{
    internal static class GameSettingsInstaller
    {
        public static void Register(IContainerBuilder builder)
        {
            builder.Register<GameSettingsModel>(Lifetime.Singleton);
            builder.Register<IGameSettingsService, GameSettingsServiceImpl>(Lifetime.Singleton);
            builder.RegisterEntryPoint<GameSettingsPresenter>();
        }
    }
}
