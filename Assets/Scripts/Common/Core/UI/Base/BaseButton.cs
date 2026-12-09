using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts.Common.UI.Base
{
    public class BaseButton : Button
    {
        private readonly HashSet<int> _pressedPointers = new();

        public void CancelPendingClicks() => _pressedPointers.Clear();

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (eventData.button == PointerEventData.InputButton.Left && IsActive() && IsInteractable())
                _pressedPointers.Add(eventData.pointerId);
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            if (eventData.button == PointerEventData.InputButton.Left
                && ExecuteEvents.GetEventHandler<IPointerClickHandler>(eventData.pointerCurrentRaycast.gameObject) != gameObject)
                _pressedPointers.Remove(eventData.pointerId);
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && _pressedPointers.Remove(eventData.pointerId))
                base.OnPointerClick(eventData);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            if (state == SelectionState.Disabled)
                CancelPendingClicks();

            base.DoStateTransition(state, instant);
        }

        protected override void OnDisable()
        {
            CancelPendingClicks();
            base.OnDisable();
        }
    }
}
