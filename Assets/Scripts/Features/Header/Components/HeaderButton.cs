using TMPro;
using UnityEngine;
using Assets.Scripts.Common.UI.Base;

namespace Scripts.Features.Header.Components
{
    public sealed class HeaderButton : BaseButton
    {
        private static readonly Color32 EnabledLabelColor = new(73, 55, 45, 255);
        private static readonly Color32 DisabledLabelColor = new(117, 107, 97, 255);

        [SerializeField] private TextMeshProUGUI _label;

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
#if UNITY_EDITOR
            if (_label == null && !Application.isPlaying)
                return;
#endif
            _label.color = state == SelectionState.Disabled ? DisabledLabelColor : EnabledLabelColor;
        }
    }
}
