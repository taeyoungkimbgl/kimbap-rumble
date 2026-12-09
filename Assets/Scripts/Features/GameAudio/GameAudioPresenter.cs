using System;
using VContainer;
using VContainer.Unity;

namespace Scripts.Features.GameAudio
{
    internal sealed class GameAudioPresenter : IPostInitializable, IDisposable
    {
        [Inject] GameAudioModel _model;
        [Inject] GameAudioView _view;

        public void PostInitialize()
        {
            _model.BgmRequested += _view.PlayBgm;
            _model.UiClickRequested += _view.PlayUiClick;
        }

        public void Dispose()
        {
            _model.BgmRequested -= _view.PlayBgm;
            _model.UiClickRequested -= _view.PlayUiClick;
            _view.Stop();
        }
    }
}
