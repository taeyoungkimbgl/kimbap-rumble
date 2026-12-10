using Assets.Scripts.Common.UI.Base;
using UnityEngine;

namespace Scripts.Features.CommonPopup.Components
{
    public sealed class CommonPopupButton : BaseButton
    {
        [SerializeField] private CommonPopupText _label;

        internal void Render(string label, bool inputEnabled, bool visible = true)
        {
            _label.SetText(label);
            interactable = inputEnabled;
            gameObject.SetActive(visible);
        }
    }
}
