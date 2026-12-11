using UnityEngine;

namespace Scripts.Features.GameAudio
{
    public sealed class GameAudioView : MonoBehaviour
    {
        [SerializeField] AudioSource _bgm;
        [SerializeField] AudioSource _uiClick;
        [SerializeField] AudioSource _equip;
        [SerializeField] AudioSource _reward;

        internal void PlayBgm()
        {
            if (!_bgm.isPlaying)
                _bgm.Play();
        }

        internal void PlayUiClick() => _uiClick.PlayOneShot(_uiClick.clip);
        internal void PlayEquip() => _equip.PlayOneShot(_equip.clip);
        internal void PlayReward() => _reward.PlayOneShot(_reward.clip);

        internal void Stop()
        {
            if (_bgm)
                _bgm.Stop();
            if (_uiClick)
                _uiClick.Stop();
            if (_equip)
                _equip.Stop();
            if (_reward)
                _reward.Stop();
        }
    }
}
