using System;
using Scripts.Features.ResultScreen.Components;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.ResultScreen
{
    public sealed class ResultScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject _canvasRoot;
        [SerializeField] private RawImage _photo;
        [SerializeField] private TextMeshProUGUI _status;
        [SerializeField] private ResultScreenButton _retry;
        [SerializeField] private GameObject _empty;
        [SerializeField] private RectTransform _cardContainer;
        [SerializeField] private ResultScreenRewardView _cardPrefab;
        private readonly List<ResultScreenRewardView> _cards = new();
        public event Action RetryRequested;
        private void Awake()
        { _canvasRoot.SetActive(false); _retry.onClick.AddListener(OnRetry); }
        private void OnDestroy()
        { if (_retry != null) _retry.onClick.RemoveListener(OnRetry); }
        public void Render(ResultScreenModel model)
        {
            _canvasRoot.SetActive(model.IsOpen);
            ClearCards();
            var ready = model.IsOpen && model.Type == ResultScreenType.Ready;
            _photo.texture = ready ? model.Context.Photo : null;
            _photo.gameObject.SetActive(ready);
            _status.gameObject.SetActive(!ready);
            _status.text = model.Type == ResultScreenType.SaveFailed ? "Couldn't save your rewards."
                : model.Type == ResultScreenType.PreparationFailed ? "Couldn't load your result." : "Loading result...";
            var failed = model.Type == ResultScreenType.SaveFailed || model.Type == ResultScreenType.PreparationFailed;
            _retry.gameObject.SetActive(failed);
            _retry.interactable = failed;
            _empty.SetActive(ready && model.Context.Rewards.Count == 0);
            if (!ready) return;
            var count = model.Context.Rewards.Count;
            var upperCount = count <= 3 ? count : (count + 1) / 2;
            for (var i = 0; i < count; i++)
            {
                var upper = i < upperCount;
                var rowCount = upper ? upperCount : count - upperCount;
                var column = upper ? i : i - upperCount;
                var card = Instantiate(_cardPrefab, _cardContainer);
                ((RectTransform)card.transform).anchoredPosition = new Vector2(
                    (column - (rowCount - 1) * 0.5f) * 256, count <= 3 ? 0 : upper ? 128 : -128);
                card.Render(model.Context.Rewards[i]);
                _cards.Add(card);
            }
        }
        private void ClearCards()
        {
            foreach (var card in _cards) { card.gameObject.SetActive(false); Destroy(card.gameObject); }
            _cards.Clear();
        }
        private void OnRetry() => RetryRequested?.Invoke();
    }
}
