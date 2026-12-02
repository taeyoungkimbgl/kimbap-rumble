using System;
using TMPro;
using UnityEngine;

namespace Scripts.Features.AlbumScreen
{
    public sealed class AlbumScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject _canvasRoot;
        [SerializeField] private GameObject _grid;
        [SerializeField] private TextMeshProUGUI _count;
        [SerializeField] private AlbumScreenPhotoView[] _cards;
        public event Action<long> PhotoSelected;
        private void Awake()
        {
            _canvasRoot.SetActive(false);
            foreach (var card in _cards) card.Selected += OnSelected;
        }
        private void OnDestroy()
        { foreach (var card in _cards) if (card != null) card.Selected -= OnSelected; }
        public void Render(AlbumScreenModel model)
        {
            _canvasRoot.SetActive(model.IsOpen);
            var ready = model.Type == AlbumScreenType.Ready;
            _count.gameObject.SetActive(ready);
            _count.text = model.PhotoCount.ToString();
            _grid.SetActive(ready && model.PhotoCount > 0);
            for (var i = 0; i < _cards.Length; i++)
            {
                if (i >= model.PagePhotos.Count) { _cards[i].Hide(); continue; }
                var photo = model.PagePhotos[i];
                _cards[i].Render(photo.PhotoId, model.GetImage(photo.PhotoId), model.IsUnavailable(photo.PhotoId));
            }
        }
        private void OnSelected(long photoId) => PhotoSelected?.Invoke(photoId);
    }
}
