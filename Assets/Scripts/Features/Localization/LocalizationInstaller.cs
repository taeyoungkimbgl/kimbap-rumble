using System;
using VContainer;
using VContainer.Unity;

namespace Scripts.Features.Localization
{
    internal static class LocalizationInstaller
    {
        public static void Register(IContainerBuilder builder, Action quitStartup)
        {
            builder.Register<ILocalizationService, LocalizationServiceImpl>(Lifetime.Singleton);
            builder.RegisterEntryPoint<LocalizationPresenter>()
                .WithParameter(nameof(quitStartup), quitStartup);
        }
    }
}
