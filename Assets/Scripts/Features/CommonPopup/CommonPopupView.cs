using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scripts.Features.CommonPopup
{
    public sealed class CommonPopupView : MonoBehaviour
    {
        [SerializeField] private GameObject _canvasRoot;
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _message;
        [SerializeField] private Button _leftButton;
        [SerializeField] private TextMeshProUGUI _leftLabel;
        [SerializeField] private Button _rightButton;
        [SerializeField] private TextMeshProUGUI _rightLabel;

        [SerializeField] private GameObject _messageContent;
        [SerializeField] private GameObject _settingsContent;
        [SerializeField] private GameObject _firstTimeGuideContent;
        [SerializeField] private TextMeshProUGUI _muteLabel;
        [SerializeField] private Button _muteButton;
        [SerializeField] private Image _muteStateImage;
        [SerializeField] private Image _guideImage;
        [SerializeField] private TextMeshProUGUI _guideDescription;
        [SerializeField] private EventTrigger _leftPointerEvents;
        [SerializeField] private EventTrigger _rightPointerEvents;
        [SerializeField] private EventTrigger _mutePointerEvents;

        private readonly HashSet<(Button Button, int Pointer)> _pressedButtons = new();
        private readonly List<(EventTrigger Trigger, EventTrigger.Entry Entry)> _inputBindings = new();
        private static readonly Color AudioEnabledColor = new Color32(222, 222, 219, 255);
        private static readonly Color MutedColor = new Color32(49, 90, 67, 255);

        public event Action LeftClicked;
        public event Action RightClicked;
        public event Action MuteClicked;

        private void Awake()
        {
            ConnectInput(_leftButton, _leftPointerEvents, OnLeftClicked);
            ConnectInput(_rightButton, _rightPointerEvents, OnRightClicked);
            ConnectInput(_muteButton, _mutePointerEvents, OnMuteClicked);
        }

        private void ConnectInput(Button button, EventTrigger trigger, Action clicked)
        {
            Bind(trigger, EventTriggerType.PointerDown, data =>
            {
                var pointer = (PointerEventData)data;
                if (pointer.button == PointerEventData.InputButton.Left)
                    _pressedButtons.Add((button, pointer.pointerId));
            });
            Bind(trigger, EventTriggerType.PointerUp, data =>
            {
                var pointer = (PointerEventData)data;
                var target = ExecuteEvents.GetEventHandler<IPointerClickHandler>(
                    pointer.pointerCurrentRaycast.gameObject);
                if (pointer.button == PointerEventData.InputButton.Left && target != button.gameObject)
                    _pressedButtons.Remove((button, pointer.pointerId));
            });
            Bind(trigger, EventTriggerType.PointerClick, data =>
            {
                var pointer = (PointerEventData)data;
                if (pointer.button == PointerEventData.InputButton.Left
                    && _pressedButtons.Remove((button, pointer.pointerId)))
                    NotifyInput(button, clicked);
            });
            Bind(trigger, EventTriggerType.Submit, _ => NotifyInput(button, clicked));
        }

        private void Bind(EventTrigger trigger, EventTriggerType type,
            UnityEngine.Events.UnityAction<BaseEventData> callback)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(callback);
            trigger.triggers.Add(entry);
            _inputBindings.Add((trigger, entry));
        }

        private static void NotifyInput(Button button, Action clicked)
        {
            if (button.IsActive() && button.IsInteractable())
                clicked();
        }

        public void Render(CommonPopupContext context, bool leftEnabled, bool rightEnabled)
        {
            // A release from the previous content must not activate a replacement action.
            _pressedButtons.Clear();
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
            _pressedButtons.Clear();
            foreach (var binding in _inputBindings)
            {
                if (binding.Trigger != null)
                    binding.Trigger.triggers.Remove(binding.Entry);
            }
            _inputBindings.Clear();
        }
    }
}
