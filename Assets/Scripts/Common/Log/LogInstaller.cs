using VContainer;

namespace Scripts.Common.Log
{
    public static class LogInstaller
    {
        public static void Register(IContainerBuilder builder)
        {
            Register(builder, new LogConfig());
        }

        public static void Register(IContainerBuilder builder, LogConfig config)
        {
            builder.RegisterInstance(config);
            builder.Register<ILogService, LogServiceImpl>(Lifetime.Singleton);
            builder.Register<LogModel>(Lifetime.Singleton);
            builder.Register<LogPresenter>(Lifetime.Singleton);
        }
    }
}
