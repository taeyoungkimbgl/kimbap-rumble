using System;
using Scripts.Constants;
using Scripts.Features.InventoryScreen.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.InventoryScreen
{
    public class InventoryScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject _canvasRoot;
        [SerializeField] private CanvasGroup _contentInput;
        [SerializeField] private InventoryScreenTab[] _tabs;
        [SerializeField] private GameObject[] _tabSelections;
        [SerializeField] private EquipmentCard[] _cards;
        [SerializeField] private GameObject _cardsRoot;
        [SerializeField] private TextMeshProUGUI _description;
        [SerializeField] private TextMeshProUGUI _listStatus;
        [SerializeField] private InventoryScreenButton _retryButton;
        [SerializeField] private TextMeshProUGUI _retryLabel;
        [SerializeField] private Image _previewImage;
        [SerializeField] private TextMeshProUGUI _previewName;
        [SerializeField] private TextMeshProUGUI _selectionStatus;

        public event Action<EquipmentType> CategoryRequested;
        public event Action<string, EquipmentType> EquipmentSelected;
        public event Action RetryRequested;

        public int CardCapacity => _cards.Length;

        private void Awake()
        {
            for (var i = 0; i < _tabs.Length; i++)
            {
                var category = (EquipmentType)i;
                _tabs[i].onClick.AddListener(() => CategoryRequested?.Invoke(category));
            }
            foreach (var card in _cards)
                card.SetListener(OnCardClicked);
            _retryButton.onClick.AddListener(OnRetryClicked);
        }

        public void SetVisible(bool visible) => _canvasRoot.SetActive(visible);

        public void SetLabels(string weapon, string shield, string accessory, string equipped, string retry)
        {
            _tabs[(int)EquipmentType.Weapon].SetLabel(weapon);
            _tabs[(int)EquipmentType.Shield].SetLabel(shield);
            _tabs[(int)EquipmentType.Accessory].SetLabel(accessory);
            foreach (var card in _cards)
                card.SetEquippedLabel(equipped);

            _retryLabel.text = retry;
        }

        public void SetInputEnabled(bool enabled)
        {
            _contentInput.interactable = enabled;
            _contentInput.blocksRaycasts = enabled;
            _retryButton.interactable = enabled;
        }

        public void ShowListMessage(string message, bool retryVisible)
        {
            _cardsRoot.SetActive(false);
            _listStatus.text = message;
            _listStatus.gameObject.SetActive(true);
            _retryButton.gameObject.SetActive(retryVisible);
            SetPreview(null, null, null, null);
        }

        public void ShowEquipment()
        {
            _cardsRoot.SetActive(true);
            _listStatus.gameObject.SetActive(false);
            _retryButton.gameObject.SetActive(false);
        }

        public void SetCategory(EquipmentType type)
        {
            for (var i = 0; i < _tabSelections.Length; i++)
                _tabSelections[i].SetActive(i == (int)type);
        }

        public void SetCard(int index, string equipmentId, EquipmentType type, string name,
            Sprite sprite, bool selected, bool equipped)
        {
            var card = _cards[index];
            card.SetEquipmentId(equipmentId);
            card.SetEquipmentType(type);
            card.SetText(name);
            card.SetSprite(sprite);
            card.SetSelected(selected);
            card.SetEquipped(equipped);
            card.SetActive(true);
        }

        public void HideCard(int index)
        {
            var card = _cards[index];
            card.SetSprite(null);
            card.SetActive(false);
        }

        public void SetPreview(Sprite sprite, string name, string description, string status)
        {
            _previewImage.sprite = sprite;
            _previewImage.gameObject.SetActive(sprite != null);
            _previewName.text = name ?? string.Empty;
            _previewName.gameObject.SetActive(!string.IsNullOrEmpty(name));
            _description.text = description ?? string.Empty;
            _description.gameObject.SetActive(!string.IsNullOrEmpty(description));
            _selectionStatus.text = status ?? string.Empty;
            _selectionStatus.gameObject.SetActive(!string.IsNullOrEmpty(status));
        }

        private void OnCardClicked(string id, EquipmentType type) => EquipmentSelected?.Invoke(id, type);
        private void OnRetryClicked() => RetryRequested?.Invoke();

        private void OnDestroy()
        {
            foreach (var tab in _tabs)
                if (tab != null) tab.onClick.RemoveAllListeners();
            foreach (var card in _cards)
                if (card != null) card.RemoveAllListeners();
            if (_retryButton != null) _retryButton.onClick.RemoveListener(OnRetryClicked);
        }
    }
}
