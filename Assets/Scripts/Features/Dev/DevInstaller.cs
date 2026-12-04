using VContainer;
using VContainer.Unity;

namespace Scripts.Features.Dev
{
    public static class DevInstaller
    {
        public static void Register(IContainerBuilder builder, DevView view)
        {
            builder.Register<DevModel>(Lifetime.Singleton);
            builder.Register<IDevService, DevServiceImpl>(Lifetime.Singleton);
            builder.RegisterComponent(view);
            builder.RegisterEntryPoint<DevPresenter>();
        }
    }
}
