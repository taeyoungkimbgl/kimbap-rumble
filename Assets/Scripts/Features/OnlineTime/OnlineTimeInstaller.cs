using Scripts.Features.OnlineTime.Modules;
using VContainer;

namespace Scripts.Features.OnlineTime
{
    public static class OnlineTimeInstaller
    {
        public static void Register(IContainerBuilder builder)
        {
            builder.Register<OnlineTimeModel>(Lifetime.Singleton);
            builder.Register<NtpTimeReader>(Lifetime.Singleton);
            builder.Register<IOnlineTimeService, OnlineTimeServiceImpl>(Lifetime.Singleton);
        }
    }
}
