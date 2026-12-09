using Scripts.Common.Core.StateMachine;
using Scripts.Features.GameAudio;
using Scripts.Features.Footer;
using Scripts.Features.Header;
using Scripts.Features.PhotoDetailScreen;
using Scripts.Features.ResultScreen;
using Scripts.Features.CommonPopup;
using VContainer;
using Scripts.Scenes.GameScene.StateMachine.Service;

namespace Scripts.Scenes.GameScene.StateMachine.ScreenState
{
    public class PhotoDetailScreenState : IState<ScreenStateType>
    {
        [Inject] IGameAudioService _audio;
        [Inject] IHeaderService _header;
        [Inject] IFooterService _footer;
        [Inject] IPhotoDetailScreenService _detail;
        [Inject] IResultScreenService _result;
        [Inject] ICommonPopupService _popup;
        [Inject] IStateMachineService _navigation;
        [Inject] StateMachineModel _model;

        public ScreenStateType StateId => ScreenStateType.PhotoDetail;

        public void Enter()
        {
            _header.SetInputEnabled(false);
            _header.Apply("PHOTO DETAIL", true);
            _header.BackRequested += OnBackRequested;
            _footer.Apply(new FooterContext(FooterType.PhotoDetail));
            _detail.Changed += OnDetailChanged;
            _detail.Open(_model.PhotoDetailId);
        }

        public void Update() { }

        public void Exit()
        {
            _footer.DiscardScreen();
            _header.SetInputEnabled(false);
            _header.BackRequested -= OnBackRequested;
            _detail.Changed -= OnDetailChanged;
            _detail.Close();
        }

        private void OnBackRequested()
        {
            _navigation.ChangeScreenState(_model.PhotoDetailReturnScreen);
            _audio.PlayUiClick();
        }

        private void OnDetailChanged()
        {
            var missing = _detail.Type == PhotoDetailScreenType.Missing;
            _model.PhotoDetailId = _detail.PhotoId;
            _footer.Apply(new FooterContext(FooterType.PhotoDetail,
                pageText: $"{_detail.PhotoNumber} / {_detail.PhotoCount}",
                pageVisible: !missing && _detail.PhotoNumber > 0,
                previousEnabled: _detail.CanPrevious, previousAction: _detail.Previous,
                nextEnabled: _detail.CanNext, nextAction: _detail.Next));
            _header.SetInputEnabled(!missing);
            if (missing)
                _popup.Show(new MessagePopupContext("Photo unavailable", "We couldn't find this photo in your album.",
                    "Album", OnMissingPhotoAlbum));
        }

        private void OnMissingPhotoAlbum()
        {
            if (_model.PhotoDetailReturnScreen != ScreenStateType.Album) _model.AlbumPage = 1;
            if (_model.ResumeResult)
            {
                _model.ResumeResult = false;
                _result.Reset();
            }
            _navigation.ChangeScreenState(ScreenStateType.Album);
            _audio.PlayUiClick();
        }
    }
}
