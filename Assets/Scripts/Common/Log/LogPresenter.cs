using VContainer;
using VContainer.Unity;

namespace Scripts.Common.Log
{
    internal sealed class LogPresenter : IInitializable
    {
        [Inject] ILogService _log;

        void IInitializable.Initialize()
        {
            _log.Initialize(LogStartupContext.Session);
        }
    }
}
