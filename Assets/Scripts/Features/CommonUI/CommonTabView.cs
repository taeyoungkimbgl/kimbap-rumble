using System;
using Scripts.Features.CommonUI.Components;
using TMPro;
using UnityEngine;

namespace Scripts.Features.CommonUI
{
    public class CommonTabView : MonoBehaviour
    {
        [SerializeField] private CommonUIButton _button;
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private GameObject _selectionOutline;

        public event Action Selected;

        private void Awake() => _button.onClick.AddListener(OnClicked);
        private void OnDestroy() => _button.onClick.RemoveListener(OnClicked);

        public void Render(string label, bool selected, bool interactable)
        {
            _label.text = label;
            _selectionOutline.SetActive(selected);
            _button.interactable = interactable;
        }

        private void OnClicked() => Selected?.Invoke();
    }
}
