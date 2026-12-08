using System;
using System.IO;
using Scripts.Common.Features.Config;
using Scripts.Common.Log;
using Scripts.Features.CommonPopup;
using Scripts.Features.Localization;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Scripts.Features.DataGateway
{
    public sealed class DataGatewayPresenter : IStartable
    {
        [Inject] IConfigService _config;
        [Inject] ILocalizationService _localization;
        [Inject] IDataGatewayService _dataGateway;
        [Inject] ICommonPopupService _popup;
        [Inject] ILogService _log;

        readonly Action _quitStartup;

        public DataGatewayPresenter(Action quitStartup)
        {
            _quitStartup = quitStartup;
        }

        void IStartable.Start()
        {
            if (!_localization.IsInitialized)
                return;

            try
            {
                var persistentDataPath = Application.persistentDataPath;
                var saveRootPath = _config.Mode == BootType.Develop
                    ? Path.Combine(persistentDataPath, "develop")
                    : persistentDataPath;
                _dataGateway.Initialize(Application.streamingAssetsPath, saveRootPath);
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Data", "DataGatewayPresenter.Start",
                    "InitializationFailed", exception: exception);
                if (!_popup.IsVisible)
                {
                    _popup.Show(new MessagePopupContext(
                        "We couldn't load the game's data.", "Please close the game.", "Quit", _quitStartup));
                }
            }
        }
    }
}
