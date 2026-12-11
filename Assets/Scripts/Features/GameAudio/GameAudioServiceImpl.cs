using Scripts.Features.GameSettings;
using VContainer;

namespace Scripts.Features.GameAudio
{
    internal sealed class GameAudioServiceImpl : IGameAudioService
    {
        [Inject] GameAudioModel _model;
        [Inject] IGameSettingsService _settings;

        public void PlayBgm() => _model.RequestBgm();

        public void PlayUiClick()
        {
            if (!_settings.Mute)
                _model.RequestUiClick();
        }

        public void PlayEquip()
        {
            if (!_settings.Mute)
                _model.RequestEquip();
        }

        public void PlayReward()
        {
            if (!_settings.Mute)
                _model.RequestReward();
        }
    }
}
