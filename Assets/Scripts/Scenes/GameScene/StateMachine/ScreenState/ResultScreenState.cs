using Scripts.Common.Core.StateMachine;
using Scripts.Common.Log;
using Scripts.Features.GameAudio;
using Scripts.Features.Footer;
using Scripts.Features.Header;
using Scripts.Features.ResultScreen;
using Scripts.Features.CommonPopup;
using VContainer;
using Scripts.Scenes.GameScene.StateMachine.Service;

namespace Scripts.Scenes.GameScene.StateMachine.ScreenState
{
    public class ResultScreenState : IState<ScreenStateType>
    {
        [Inject] IGameAudioService _audio;
        [Inject] IHeaderService _header;
        [Inject] IFooterService _footer;
        [Inject] IResultScreenService _result;
        [Inject] ICommonPopupService _popup;
        [Inject] IStateMachineService _navigation;
        [Inject] StateMachineModel _model;
        [Inject] ILogService _log;

        public ScreenStateType StateId => ScreenStateType.Result;

        public void Enter()
        {
            _header.SetInputEnabled(false);
            _header.Apply("RUMBLE RESULT", false);
            _result.Changed += OnResultChanged;
            if (_model.ResumeResult)
            {
                _model.ResumeResult = false;
                _result.Resume();
            }
            else
            {
                var (rumbleId, confirmedUtcSeconds) = _model.VerifiedRumble.Value;
                _model.VerifiedRumble = null;
                _result.Open(rumbleId, confirmedUtcSeconds);
            }
        }

        public void Update() { }

        public void Exit()
        {
            _footer.DiscardScreen();
            _header.SetInputEnabled(false);
            _result.Changed -= OnResultChanged;
            if (_model.ResumeResult)
                _result.Close();
            else
                _result.Reset();
        }

        private void OnResultChanged()
        {
            var ready = _result.Type == ResultScreenType.Ready;
            _footer.Apply(new FooterContext(FooterType.Result, "VIEW PHOTO", ready, OnResultPhotoRequested,
                "CONTINUE", ready, OnContinue));
            _header.SetInputEnabled(false);
            if (_result.Type == ResultScreenType.Loading) _popup.CloseMessage();
            else if (_result.Type == ResultScreenType.SaveFailed || _result.Type == ResultScreenType.PreparationFailed)
                _popup.Show(new MessagePopupContext(_result.Type == ResultScreenType.SaveFailed
                    ? "Couldn't save your rewards" : "Couldn't load your result", "Please try again.",
                    "Retry", RetryResult, leftLabel: "Close", leftAction: _audio.PlayUiClick));
        }

        private void OnResultPhotoRequested()
        {
            _model.ResumeResult = true;
            _model.PhotoDetailId = _result.PhotoId;
            _model.PhotoDetailReturnScreen = ScreenStateType.Result;
            _navigation.ChangeScreenState(ScreenStateType.PhotoDetail);
            _audio.PlayUiClick();
            RecordAction("ViewResultPhoto", "Destination=PhotoDetail");
        }

        private void OnContinue()
        {
            _navigation.ChangeScreenState(ScreenStateType.Home);
            _audio.PlayUiClick();
            RecordAction("Continue", "Destination=Home");
        }

        private void RetryResult()
        {
            _result.Retry();
            RecordAction("RetryResult", "Result=Requested");
        }

        private void RecordAction(string action, string detail)
        {
            _log.Write(LogLevelType.INFO, "UI", nameof(ResultScreenState) + "." + action,
                "Requested", detail);
        }
    }
}
