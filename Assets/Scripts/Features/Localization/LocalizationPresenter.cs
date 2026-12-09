using System;
using Scripts.Common.Log;
using Scripts.Features.CommonPopup;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Scripts.Features.Localization
{
    internal sealed class LocalizationPresenter : IInitializable
    {
        [Inject] ILocalizationService _localization;
        [Inject] ICommonPopupService _popup;
        [Inject] ILogService _log;

        readonly Action _quitStartup;

        public LocalizationPresenter(Action quitStartup)
        {
            _quitStartup = quitStartup;
        }

        void IInitializable.Initialize()
        {
            try
            {
                _localization.Initialize(Application.streamingAssetsPath);
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Localization", "LocalizationPresenter.Initialize",
                    "InitializationFailed", exception: exception);
                if (!_popup.IsVisible)
                {
                    _popup.Show(new MessagePopupContext(
                        "We couldn’t load the game’s text.", "Please close the game.", "Quit", _quitStartup));
                }
            }
        }
    }
}
