using System;
using VContainer;

namespace Scripts.Common.Features.Config
{
    public class ConfigServiceImpl : IConfigService
    {
        [Inject] ConfigModel _model;

        public BootType Mode => _model.Selection?.Mode
            ?? throw new InvalidOperationException("The boot mode has not been initialized.");

        public Enviourment GetConfigs() => _model.Selection?.Environment;
    }
}
