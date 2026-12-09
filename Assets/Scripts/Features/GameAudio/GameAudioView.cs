using UnityEngine;

namespace Scripts.Features.GameAudio
{
    public sealed class GameAudioView : MonoBehaviour
    {
        [SerializeField] AudioSource _bgm;
        [SerializeField] AudioSource _uiClick;

        internal void PlayBgm()
        {
            if (!_bgm.isPlaying)
                _bgm.Play();
        }

        internal void PlayUiClick() => _uiClick.PlayOneShot(_uiClick.clip);

        internal void Stop()
        {
            if (_bgm)
                _bgm.Stop();
            if (_uiClick)
                _uiClick.Stop();
        }
    }
}
