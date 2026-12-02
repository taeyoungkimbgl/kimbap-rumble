using VContainer;

namespace Scripts.Features.Rumble
{
    public static class RumbleInstaller
    {
        public static void Register(IContainerBuilder builder)
        {
            builder.Register<RumbleModel>(Lifetime.Singleton);
            builder.Register<IRumbleService, RumbleServiceImpl>(Lifetime.Singleton);
        }
    }
}
