using Assets.Scripts.Common.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.Dev.Components
{
    public sealed class DevButton : BaseButton<DevButtonType>
    {
        private static readonly Color UnselectedColor = new Color(1f, 248f / 255f, 233f / 255f, 0.6f);
        private static readonly Color SelectedColor = new Color(181f / 255f, 197f / 255f, 166f / 255f, 0.6f);

        [SerializeField] private Image _background;
        [SerializeField] private Outline _selectionOutline;

        public void SetSelected(bool selected)
        {
            _background.color = selected ? SelectedColor : UnselectedColor;
            _selectionOutline.enabled = selected;
        }
    }
}
