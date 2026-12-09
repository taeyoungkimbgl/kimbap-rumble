using System;

namespace Scripts.Features.GameAudio
{
    internal sealed class GameAudioModel
    {
        public event Action BgmRequested;
        public event Action UiClickRequested;

        public void RequestBgm() => BgmRequested?.Invoke();
        public void RequestUiClick() => UiClickRequested?.Invoke();
    }
}
