using System;
using Scripts.Features.CommonPopup;
using UnityEngine;

namespace Scripts.Scenes.SystemScene
{
    public class SystemSceneView : MonoBehaviour
    {
        ICommonPopupService _commonPopup;
        Action _quitStartup;

        internal event Action<bool> ApplicationPauseChanged;
        internal event Action ShutdownRequested;

        void OnApplicationPause(bool paused) => ApplicationPauseChanged?.Invoke(paused);

        void OnApplicationQuit() => RequestShutdown();

        internal void RequestShutdown() => ShutdownRequested?.Invoke();

        internal void InitializeStartupFailure(ICommonPopupService commonPopup, Action quit)
        {
            _commonPopup = commonPopup;
            _quitStartup = quit;
        }

        internal void ShowStartupFailure()
        {
            ShowStartupFailure("We couldn't open the game.", "Please close the game and try again.");
        }

        internal void ShowStartupFailure(string title, string message)
        {
            if (!_commonPopup.IsVisible)
                _commonPopup.Show(new MessagePopupContext(title, message, "Quit", _quitStartup));
        }
    }
}
