using VContainer;
using VContainer.Unity;

namespace Scripts.Features.PhotoDetailScreen
{
    public static class PhotoDetailScreenInstaller
    {
        public static void Register(IContainerBuilder builder, PhotoDetailScreenView view)
        {
            builder.Register<PhotoDetailScreenModel>(Lifetime.Singleton);
            builder.Register<IPhotoDetailScreenService, PhotoDetailScreenServiceImpl>(Lifetime.Singleton);
            builder.RegisterComponent(view);
            builder.RegisterEntryPoint<PhotoDetailScreenPresenter>();
        }
    }
}
