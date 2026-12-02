using VContainer;
using VContainer.Unity;

namespace Scripts.Features.Footer
{
    public static class FooterInstaller
    {
        public static void Register(IContainerBuilder builder, FooterView view)
        {
            builder.Register<FooterModel>(Lifetime.Singleton);
            builder.Register<IFooterService, FooterServiceImpl>(Lifetime.Singleton);
            builder.RegisterComponent(view);
            builder.RegisterEntryPoint<FooterPresenter>();
        }
    }
}
