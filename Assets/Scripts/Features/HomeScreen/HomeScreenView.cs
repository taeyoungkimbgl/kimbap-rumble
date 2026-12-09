using System;
using Assets.Scripts.Common.UI.Base;
using Scripts.Constants;
using Scripts.Features.HomeScreen.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.HomeScreen
{
    public class HomeScreenView : BaseView
    {
        [SerializeField] private GameObject _canvasRoot;
        [SerializeField] private EquipmentSlot[] _slots;
        [SerializeField] private Image[] _equipmentIcons;
        [SerializeField] private TextMeshProUGUI[] _equipmentNames;
        [SerializeField] private GameObject _characterRoot;
        [SerializeField] private Image[] _characterLayers;
        [SerializeField] private HomeScreenButton _actionButton;
        [SerializeField] private TextMeshProUGUI _actionLabel;
        [SerializeField] private GameObject _statusPanel;
        [SerializeField] private TextMeshProUGUI _progressLabel;
        [SerializeField] private TextMeshProUGUI _lockText;
        [SerializeField] private TextMeshProUGUI _statusText;

        private TMP_FontAsset _equipmentFont;

        public event Action<EquipmentType> EquipmentRequested;
        public event Action MainActionRequested;

        protected override void Awake()
        {
            base.Awake();
            _equipmentFont = TMP_FontAsset.CreateFontAsset("Arial", "Regular");
            if (_equipmentFont != null)
            {
                foreach (var label in _equipmentNames)
                    label.font = _equipmentFont;
            }

            foreach (var slot in _slots)
                slot.SetListener(OnEquipmentClicked);
            _actionButton.onClick.AddListener(OnActionClicked);
        }

        public void SetVisible(bool visible) => _canvasRoot.SetActive(visible);

        public void RenderState(HomeScreenType state, bool mainActionEnabled, bool inputEnabled, bool gearLocked)
        {
            var unknownGear = state == HomeScreenType.Loading || state == HomeScreenType.LoadFailed;
            var panelVisible = state == HomeScreenType.Loading || state == HomeScreenType.Starting
                || state == HomeScreenType.Running || state == HomeScreenType.Connecting;
            _characterRoot.SetActive(!unknownGear);
            for (var i = 0; i < _slots.Length; i++)
            {
                _slots[i].IsEnabled = inputEnabled && !unknownGear;
                _equipmentIcons[i].gameObject.SetActive(!unknownGear);
                _equipmentNames[i].gameObject.SetActive(!unknownGear);
            }

            // Reset old presses before switching action purpose or state.
            _actionButton.gameObject.SetActive(false);
            _statusPanel.SetActive(panelVisible);
            _progressLabel.text = state switch
            {
                HomeScreenType.Loading => "Loading...",
                HomeScreenType.Starting => "Starting...",
                HomeScreenType.Connecting => "CONNECTING...",
                _ => "RUMBLING..."
            };
            _actionLabel.text = state switch
            {
                HomeScreenType.LoadFailed => "RETRY",
                HomeScreenType.ResultReady => "VIEW RESULT",
                HomeScreenType.ReconnectRequired => "RECONNECT",
                _ => "RUMBLE!"
            };
            _actionLabel.fontSize = _actionLabel.text == "RUMBLE!" ? 56 : 40;
            _actionLabel.rectTransform.sizeDelta = new Vector2(400, _actionLabel.fontSize == 56 ? 64 : 56);
            _actionButton.interactable = mainActionEnabled;
            _actionButton.gameObject.SetActive(!panelVisible);

            _lockText.gameObject.SetActive(gearLocked);
            _lockText.text = "Gear changes after the result.";
            _statusText.text = state == HomeScreenType.LoadFailed ? "Couldn't load your Rumble. Please try again."
                : state == HomeScreenType.NotReady ? "Rumble isn't ready yet."
                : state == HomeScreenType.ReconnectRequired ? "Couldn't check the time. Please reconnect."
                : state == HomeScreenType.StartFailed ? "Couldn't start your Rumble. Please try again." : string.Empty;
            _statusText.gameObject.SetActive(_statusText.text.Length != 0);
        }

        public void SetEquipmentId(EquipmentType type, string equipmentId)
            => _slots[(int)type].SetEquipmentId(equipmentId);

        public void SetEquipment(EquipmentType type, string equipmentId, string name, Sprite icon)
        {
            var index = (int)type;
            SetEquipmentId(type, equipmentId);
            _slots[index].SetText(name);
            _slots[index].SetSprite(icon);
            _equipmentIcons[index].enabled = icon != null;
        }

        public void SetCharacterLayer(int layer, Sprite sprite, Vector2 position, Vector2 size,
            float rotation, int drawOrder)
        {
            var image = _characterLayers[layer];
            image.sprite = sprite;
            image.enabled = sprite != null;
            image.rectTransform.anchoredPosition = position;
            image.rectTransform.sizeDelta = size;
            image.rectTransform.localRotation = Quaternion.Euler(0, 0, rotation);
            image.transform.SetSiblingIndex(drawOrder);
        }

        private void OnEquipmentClicked(string equipmentId, EquipmentType type) => EquipmentRequested?.Invoke(type);
        private void OnActionClicked() => MainActionRequested?.Invoke();

        private void OnDestroy()
        {
            foreach (var slot in _slots)
                if (slot != null) slot.RemoveAllListeners();
            if (_actionButton != null)
                _actionButton.onClick.RemoveListener(OnActionClicked);
            if (_equipmentFont != null)
                Destroy(_equipmentFont);
        }
    }
}
