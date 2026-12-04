using Scripts.Features.PhotoComposition.Modules;
using VContainer;

namespace Scripts.Features.PhotoComposition
{
    public static class PhotoCompositionInstaller
    {
        public static void Register(IContainerBuilder builder)
        {
            builder.Register<PhotoCompositionModel>(Lifetime.Singleton);
            builder.Register<PhotoCompositionFactory>(Lifetime.Singleton);
            builder.Register<PhotoCompositionThumbnailFactory>(Lifetime.Singleton);
            builder.Register<ThumbnailReader>(Lifetime.Singleton);
            builder.Register<ThumbnailWriter>(Lifetime.Singleton);
            builder.Register<IPhotoCompositionService, PhotoCompositionServiceImpl>(Lifetime.Singleton);
        }
    }
}
