using System;
using Scripts.Features.CommonPopup.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.CommonPopup
{
    public sealed class CommonPopupView : MonoBehaviour
    {
        [SerializeField] private GameObject _canvasRoot;
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _message;
        [SerializeField] private CommonPopupButton _leftButton;
        [SerializeField] private TextMeshProUGUI _leftLabel;
        [SerializeField] private CommonPopupButton _rightButton;
        [SerializeField] private TextMeshProUGUI _rightLabel;

        [SerializeField] private GameObject _messageContent;
        [SerializeField] private GameObject _settingsContent;
        [SerializeField] private GameObject _firstTimeGuideContent;
        [SerializeField] private TextMeshProUGUI _muteLabel;
        [SerializeField] private CommonPopupButton _muteButton;
        [SerializeField] private Image _muteStateImage;
        [SerializeField] private Image _guideImage;
        [SerializeField] private TextMeshProUGUI _guideDescription;

        private static readonly Color AudioEnabledColor = new Color32(222, 222, 219, 255);
        private static readonly Color MutedColor = new Color32(49, 90, 67, 255);

        public event Action LeftClicked;
        public event Action RightClicked;
        public event Action MuteClicked;

        private void Awake()
        {
            _leftButton.onClick.AddListener(OnLeftClicked);
            _rightButton.onClick.AddListener(OnRightClicked);
            _muteButton.onClick.AddListener(OnMuteClicked);
        }

        public void Render(CommonPopupContext context, bool leftEnabled, bool rightEnabled)
        {
            // A release from the previous content must not activate a replacement action.
            _leftButton.CancelPendingClicks();
            _rightButton.CancelPendingClicks();
            _muteButton.CancelPendingClicks();
            if (context == null)
            {
                _guideImage.sprite = null;
                _guideImage.enabled = false;
                _canvasRoot.SetActive(false);
                return;
            }

            _title.text = context.Title;
            _messageContent.SetActive(context.Type == CommonPopupType.Message);
            _settingsContent.SetActive(context.Type == CommonPopupType.Settings);
            _firstTimeGuideContent.SetActive(context.Type == CommonPopupType.FirstTimeGuide);
            _leftButton.gameObject.SetActive(context.HasLeftButton);
            _leftLabel.text = context.LeftLabel;
            _leftButton.interactable = leftEnabled;
            _rightLabel.text = context.RightLabel;
            _rightButton.interactable = rightEnabled;

            switch (context.Type)
            {
                case CommonPopupType.Message:
                    _message.text = context.Message;
                    break;
                case CommonPopupType.Settings:
                    _muteLabel.text = context.MuteLabel;
                    _muteStateImage.color = context.Muted ? MutedColor : AudioEnabledColor;
                    _muteButton.interactable = context.MuteEnabled;
                    break;
                case CommonPopupType.FirstTimeGuide:
                    _guideDescription.text = context.GuideDescription;
                    _guideImage.sprite = context.GuideImage;
                    _guideImage.enabled = context.GuideImage != null;
                    break;
            }

            _canvasRoot.SetActive(true);
        }

        private void OnLeftClicked() => LeftClicked?.Invoke();
        private void OnRightClicked() => RightClicked?.Invoke();
        private void OnMuteClicked() => MuteClicked?.Invoke();

        private void OnDestroy()
        {
            if (_leftButton)
                _leftButton.onClick.RemoveListener(OnLeftClicked);
            if (_rightButton)
                _rightButton.onClick.RemoveListener(OnRightClicked);
            if (_muteButton)
                _muteButton.onClick.RemoveListener(OnMuteClicked);
        }
    }
}
