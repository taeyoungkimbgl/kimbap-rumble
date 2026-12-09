using System;
using Scripts.Features.AlbumScreen.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.AlbumScreen
{
    public sealed class AlbumScreenPhotoView : MonoBehaviour
    {
        [SerializeField] private AlbumScreenButton _button;
        [SerializeField] private RawImage _image;
        [SerializeField] private TextMeshProUGUI _status;
        private long _photoId;
        public event Action<long> Selected;
        private void Awake() => _button.onClick.AddListener(OnSelected);
        private void OnDestroy()
        { if (_button != null) _button.onClick.RemoveListener(OnSelected); }
        public void Render(long photoId, Texture image, bool unavailable)
        {
            _photoId = photoId;
            gameObject.SetActive(true);
            _image.texture = image;
            _image.gameObject.SetActive(image != null);
            _status.gameObject.SetActive(image == null);
            _status.text = unavailable ? "Photo unavailable" : "Loading...";
            _button.interactable = true;
        }
        public void Hide()
        { _image.texture = null; gameObject.SetActive(false); }
        private void OnSelected() => Selected?.Invoke(_photoId);
    }
}
