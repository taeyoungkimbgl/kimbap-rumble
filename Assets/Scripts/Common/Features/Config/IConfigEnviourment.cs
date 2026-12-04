namespace Scripts.Common.Features.Config
{
    public interface IConfigEnviourment
    {
        (BootType Mode, Enviourment Environment) GetEnviourment();
    }
}
