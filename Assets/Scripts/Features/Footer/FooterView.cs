using System;
using Scripts.Features.Footer.Components;
using TMPro;
using UnityEngine;

namespace Scripts.Features.Footer
{
    public sealed class FooterView : MonoBehaviour
    {
        [SerializeField] private GameObject _standardActions;
        [SerializeField] private GameObject _pagination;
        [SerializeField] private FooterButton _button1;
        [SerializeField] private TextMeshProUGUI _label1;
        [SerializeField] private FooterButton _button2;
        [SerializeField] private TextMeshProUGUI _label2;
        [SerializeField] private FooterButton _previous;
        [SerializeField] private TextMeshProUGUI _pageNumber;
        [SerializeField] private FooterButton _next;

        public event Action FirstClicked;
        public event Action SecondClicked;
        public event Action PreviousClicked;
        public event Action NextClicked;

        private void Awake()
        {
            _standardActions.SetActive(false);
            _pagination.SetActive(false);
            _button1.onClick.AddListener(OnFirstClicked);
            _button2.onClick.AddListener(OnSecondClicked);
            _previous.onClick.AddListener(OnPreviousClicked);
            _next.onClick.AddListener(OnNextClicked);
        }

        public void Render(FooterContext context, bool inputEnabled)
        {
            var showStandardActions = context?.HasStandardActions == true;
            var showPagination = context?.HasPagination == true;

            if (showStandardActions)
            {
                ((RectTransform)_button1.transform).anchoredPosition =
                    new Vector2(context.HasSecondAction ? 496 : 760, 0);
                _label1.text = context.FirstLabel;
                _button1.interactable = inputEnabled && context.FirstEnabled;
                _label2.text = context.SecondLabel;
                _button2.interactable = inputEnabled && context.HasSecondAction && context.SecondEnabled;
                _button2.gameObject.SetActive(context.HasSecondAction);
            }

            if (showPagination)
            {
                _pageNumber.text = context.PageText;
                _pageNumber.gameObject.SetActive(context.PageVisible);
                _previous.interactable = inputEnabled && context.PreviousEnabled;
                _next.interactable = inputEnabled && context.NextEnabled;
            }

            _standardActions.SetActive(showStandardActions);
            _pagination.SetActive(showPagination);
        }

        public void DisableInput()
        {
            _button1.interactable = false;
            _button2.interactable = false;
            _previous.interactable = false;
            _next.interactable = false;
        }

        private void OnFirstClicked() => FirstClicked?.Invoke();
        private void OnSecondClicked() => SecondClicked?.Invoke();
        private void OnPreviousClicked() => PreviousClicked?.Invoke();
        private void OnNextClicked() => NextClicked?.Invoke();

        private void OnDestroy()
        {
            if (_button1 != null) _button1.onClick.RemoveListener(OnFirstClicked);
            if (_button2 != null) _button2.onClick.RemoveListener(OnSecondClicked);
            if (_previous != null) _previous.onClick.RemoveListener(OnPreviousClicked);
            if (_next != null) _next.onClick.RemoveListener(OnNextClicked);
        }
    }
}
