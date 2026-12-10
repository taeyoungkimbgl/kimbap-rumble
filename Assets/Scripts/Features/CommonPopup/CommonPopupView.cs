using System;
using Scripts.Features.CommonPopup.Components;
using UnityEngine;

namespace Scripts.Features.CommonPopup
{
    public sealed class CommonPopupView : MonoBehaviour
    {
        [SerializeField] private GameObject _canvasRoot;
        [SerializeField] private CommonPopupText _title;
        [SerializeField] private CommonPopupText _message;
        [SerializeField] private CommonPopupButton _leftButton;
        [SerializeField] private CommonPopupButton _rightButton;

        [SerializeField] private CommonPopupPanel _messageContent;
        [SerializeField] private CommonPopupPanel _settingsContent;
        [SerializeField] private CommonPopupPanel _firstTimeGuideContent;
        [SerializeField] private CommonPopupText _muteLabel;
        [SerializeField] private CommonPopupButton _muteButton;
        [SerializeField] private CommonPopupImage _muteStateImage;
        [SerializeField] private CommonPopupImage _guideImage;
        [SerializeField] private CommonPopupText _guideDescription;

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
                _guideImage.SetGuideSprite(null);
                _canvasRoot.SetActive(false);
                return;
            }

            _title.SetText(context.Title);
            _messageContent.IsEnabled = context.Type == CommonPopupType.Message;
            _settingsContent.IsEnabled = context.Type == CommonPopupType.Settings;
            _firstTimeGuideContent.IsEnabled = context.Type == CommonPopupType.FirstTimeGuide;
            _leftButton.Render(context.LeftLabel, leftEnabled, context.HasLeftButton);
            _rightButton.Render(context.RightLabel, rightEnabled);

            switch (context.Type)
            {
                case CommonPopupType.Message:
                    _message.SetText(context.Message);
                    break;
                case CommonPopupType.Settings:
                    _muteLabel.SetText(context.MuteLabel);
                    _muteStateImage.SetColor(context.Muted ? MutedColor : AudioEnabledColor);
                    _muteButton.interactable = context.MuteEnabled;
                    break;
                case CommonPopupType.FirstTimeGuide:
                    _guideDescription.SetText(context.GuideDescription);
                    _guideImage.SetGuideSprite(context.GuideImage);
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
