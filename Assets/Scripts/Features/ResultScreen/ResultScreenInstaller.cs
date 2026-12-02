using VContainer;
using VContainer.Unity;

namespace Scripts.Features.ResultScreen
{
    public static class ResultScreenInstaller
    {
        public static void Register(IContainerBuilder builder, ResultScreenView view)
        {
            builder.Register<ResultScreenModel>(Lifetime.Singleton);
            builder.Register<IResultScreenService, ResultScreenServiceImpl>(Lifetime.Singleton);
            builder.RegisterComponent(view);
            builder.RegisterEntryPoint<ResultScreenPresenter>();
        }
    }
}
