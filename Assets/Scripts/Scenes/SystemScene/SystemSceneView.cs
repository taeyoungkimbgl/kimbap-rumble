using System;
using Scripts.Features.MessagePopup;
using UnityEngine;

namespace Scripts.Scenes.SystemScene
{
    public class SystemSceneView : MonoBehaviour
    {
        internal static readonly (string Title, string Message) TextLoadFailed =
            ("We couldn’t load the game’s text.", "Please try again.");
        internal static readonly (string Title, string Message) ContentLoadFailed =
            ("We couldn't load the game's content.", "Please try again.");
        internal static readonly (string Title, string Message) SaveLoadFailed =
            ("We couldn't read your save.", "Your data hasn't been changed.");
        internal static readonly (string Title, string Message) StartupFailed =
            ("We couldn't open the game.", "Please try again.");

        public event Action ApplicationPaused;
        public event Action ApplicationResumed;
        public event Action ApplicationQuitting;

        IMessagePopupService _messagePopup;
        Action _retryStartup;
        Action _quitStartup;
        bool _applicationPaused;

        internal void InitializeStartupFailure(IMessagePopupService messagePopup, Action retry, Action quit)
        {
            _messagePopup = messagePopup;
            _retryStartup = retry;
            _quitStartup = quit;
        }

        internal void ShowStartupFailure((string Title, string Message) message)
        {
            _messagePopup.Show(new MessagePopupContext(message.Title, message.Message,
                "Retry", _retryStartup, leftLabel: "Quit", leftAction: _quitStartup));
        }

        void OnApplicationPause(bool pauseStatus)
        {
            if (_applicationPaused == pauseStatus)
                return;

            _applicationPaused = pauseStatus;
            if (pauseStatus)
                ApplicationPaused?.Invoke();
            else
                ApplicationResumed?.Invoke();
        }

        void OnApplicationQuit()
        {
            ApplicationQuitting?.Invoke();
        }
    }
}
