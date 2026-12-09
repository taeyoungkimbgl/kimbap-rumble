using System;
using Scripts.Features.PhotoDetailScreen.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.PhotoDetailScreen
{
    public sealed class PhotoDetailScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject _canvasRoot;
        [SerializeField] private RawImage _image;
        [SerializeField] private TextMeshProUGUI _status;
        [SerializeField] private PhotoDetailScreenButton _retry;
        public event Action RetryRequested;
        private void Awake()
        { _canvasRoot.SetActive(false); _retry.onClick.AddListener(OnRetry); }
        private void OnDestroy()
        { if (_retry != null) _retry.onClick.RemoveListener(OnRetry); }
        public void Render(PhotoDetailScreenModel model)
        {
            _canvasRoot.SetActive(model.IsOpen);
            _image.texture = model.Image;
            _image.gameObject.SetActive(model.Type == PhotoDetailScreenType.Ready);
            _status.gameObject.SetActive(model.Type != PhotoDetailScreenType.Ready
                && model.Type != PhotoDetailScreenType.Missing);
            _status.text = model.Type == PhotoDetailScreenType.Loading
                ? "Loading photo..." : "Couldn't load this photo.";
            _retry.gameObject.SetActive(model.Type == PhotoDetailScreenType.ReadFailed);
            _retry.interactable = model.Type == PhotoDetailScreenType.ReadFailed;
        }
        private void OnRetry() => RetryRequested?.Invoke();
    }
}
