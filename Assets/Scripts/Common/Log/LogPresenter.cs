using VContainer;
using VContainer.Unity;

namespace Scripts.Common.Log
{
    internal sealed class LogPresenter : IStartable
    {
        [Inject] ILogService _log;

        void IStartable.Start()
        {
            _log.Initialize(LogStartupContext.Session);
        }
    }
}
