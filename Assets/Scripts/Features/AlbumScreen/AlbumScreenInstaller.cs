using VContainer;
using VContainer.Unity;

namespace Scripts.Features.AlbumScreen
{
    public static class AlbumScreenInstaller
    {
        public static void Register(IContainerBuilder builder, AlbumScreenView view)
        {
            builder.Register<AlbumScreenModel>(Lifetime.Singleton);
            builder.Register<IAlbumScreenService, AlbumScreenServiceImpl>(Lifetime.Singleton);
            builder.RegisterComponent(view);
            builder.RegisterEntryPoint<AlbumScreenPresenter>();
        }
    }
}
