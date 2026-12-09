using System;
using System.Runtime.ExceptionServices;
using Scripts.Common.Log;
using VContainer;
using VContainer.Unity;

namespace Scripts.Common.Features.Config
{
    public class ConfigPresenter : IInitializable
    {
        [Inject] ConfigModel _model;
        [Inject] IConfigEnviourment _configEnviourment;
        [Inject] ILogService _log;

        readonly Action<string, string> _showStartupFailure;

        public ConfigPresenter(Action<string, string> showStartupFailure)
        {
            _showStartupFailure = showStartupFailure;
        }

        void IInitializable.Initialize()
        {
            try
            {
                _model.Selection = _configEnviourment.GetEnviourment();
                _model.InitializationFailure = null;
            }
            catch (Exception exception)
            {
                _model.InitializationFailure = ExceptionDispatchInfo.Capture(exception);
                _log.Write(LogLevelType.ERROR, "Config", "ConfigPresenter.Initialize",
                    "InitializationFailed", exception: exception);
                _showStartupFailure("We couldn't load the game's settings.", "Please close the game.");
            }
        }
    }
}
