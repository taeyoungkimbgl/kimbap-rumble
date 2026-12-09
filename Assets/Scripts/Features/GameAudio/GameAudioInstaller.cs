using VContainer;
using VContainer.Unity;

namespace Scripts.Features.GameAudio
{
    internal static class GameAudioInstaller
    {
        public static void Register(IContainerBuilder builder, GameAudioView view)
        {
            builder.Register<GameAudioModel>(Lifetime.Singleton);
            builder.Register<IGameAudioService, GameAudioServiceImpl>(Lifetime.Singleton);
            builder.RegisterComponent(view);
            builder.RegisterEntryPoint<GameAudioPresenter>();
        }
    }
}
