using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.MessagePopup
{
    public sealed class MessagePopupView : MonoBehaviour
    {
        [SerializeField] private GameObject _canvasRoot;
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _message;
        [SerializeField] private Button _leftButton;
        [SerializeField] private TextMeshProUGUI _leftLabel;
        [SerializeField] private Button _rightButton;
        [SerializeField] private TextMeshProUGUI _rightLabel;

        public event Action LeftClicked;
        public event Action RightClicked;

        private void Awake()
        {
            _leftButton.onClick.AddListener(OnLeftClicked);
            _rightButton.onClick.AddListener(OnRightClicked);
        }

        public void Render(MessagePopupContext context, bool leftEnabled, bool rightEnabled)
        {
            // Disabling the old hierarchy also cancels an in-flight pointer press.
            _canvasRoot.SetActive(false);
            if (context == null)
                return;

            _title.text = context.Title;
            _message.text = context.Message;
            _leftButton.gameObject.SetActive(context.HasLeftButton);
            _leftLabel.text = context.LeftLabel ?? string.Empty;
            _leftButton.interactable = leftEnabled;
            _rightLabel.text = context.RightLabel;
            _rightButton.interactable = rightEnabled;
            _canvasRoot.SetActive(true);
        }

        private void OnLeftClicked() => LeftClicked?.Invoke();
        private void OnRightClicked() => RightClicked?.Invoke();

        private void OnDestroy()
        {
            if (_leftButton != null)
                _leftButton.onClick.RemoveListener(OnLeftClicked);
            if (_rightButton != null)
                _rightButton.onClick.RemoveListener(OnRightClicked);
        }
    }
}
