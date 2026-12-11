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
            _model.EquipRequested += _view.PlayEquip;
            _model.RewardRequested += _view.PlayReward;
        }

        public void Dispose()
        {
            _model.BgmRequested -= _view.PlayBgm;
            _model.UiClickRequested -= _view.PlayUiClick;
            _model.EquipRequested -= _view.PlayEquip;
            _model.RewardRequested -= _view.PlayReward;
            _view.Stop();
        }
    }
}
