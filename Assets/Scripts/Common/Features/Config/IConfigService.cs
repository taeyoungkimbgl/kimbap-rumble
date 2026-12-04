namespace Scripts.Common.Features.Config
{
    public interface IConfigService
    {
        BootType Mode { get; }
        Enviourment GetConfigs();
    }
}
