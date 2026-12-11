using System;

namespace Scripts.Features.GameAudio
{
    internal sealed class GameAudioModel
    {
        public event Action BgmRequested;
        public event Action UiClickRequested;
        public event Action EquipRequested;
        public event Action RewardRequested;

        public void RequestBgm() => BgmRequested?.Invoke();
        public void RequestUiClick() => UiClickRequested?.Invoke();
        public void RequestEquip() => EquipRequested?.Invoke();
        public void RequestReward() => RewardRequested?.Invoke();
    }
}
