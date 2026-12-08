using System.Runtime.ExceptionServices;

namespace Scripts.Common.Features.Config
{
    public class ConfigModel
    {
        public (BootType Mode, Enviourment Environment)? Selection;
        internal ExceptionDispatchInfo InitializationFailure;
    }
}
