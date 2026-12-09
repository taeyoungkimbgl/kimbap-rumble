using System;
using Assets.Scripts.Common.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.Dev.Components
{
    public sealed class DevButton : BaseButton
    {
        private static readonly Color UnselectedColor = new Color(1f, 248f / 255f, 233f / 255f, 0.6f);
        private static readonly Color SelectedColor = new Color(181f / 255f, 197f / 255f, 166f / 255f, 0.6f);

        [SerializeField] private DevButtonType key;
        [SerializeField] private Image _background;
        [SerializeField] private Outline _selectionOutline;

        public DevButtonType Key => key;
        public event Action<DevButtonType> Clicked;

        protected override void Awake()
        {
            base.Awake();
            onClick.AddListener(NotifyClick);
        }

        protected override void OnDestroy()
        {
            onClick.RemoveListener(NotifyClick);
            base.OnDestroy();
        }

        private void NotifyClick() => Clicked?.Invoke(key);

        public void SetSelected(bool selected)
        {
            _background.color = selected ? SelectedColor : UnselectedColor;
            _selectionOutline.enabled = selected;
        }
    }
}
