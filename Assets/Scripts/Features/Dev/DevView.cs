using System;
using Assets.Scripts.Common.UI.Base;
using Scripts.Features.Dev.Components;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.Dev
{
    [DefaultExecutionOrder(-6000)]
    public sealed class DevView : BaseView
    {
        private static readonly DevButtonType[] Buttons =
        {
            DevButtonType.DevToggleButton,
            DevButtonType.ActionsToggleButton,
            DevButtonType.LogsToggleButton,
            DevButtonType.MonitorToggleButton,
            DevButtonType.FinishRumbleDebugButton
        };

        [SerializeField] private CanvasGroup _input;
        [SerializeField] private ScrollRect _actionsScroll;
        [SerializeField] private ScrollRect _logScroll;

        public event Action<DevButtonType> ButtonClicked;

        public void BindButtons()
        {
            GetUI<DevText, DevTextType>(DevTextType.FinishRumbleDebugButtonLabel)
                .SetText("FINISH RUMBLE (DEBUG)");
            foreach (var key in Buttons)
                GetUI<DevButton, DevButtonType>(key).SetListener(() => ButtonClicked?.Invoke(key));
        }

        public void UnbindButtons()
        {
            foreach (var key in Buttons)
                GetUI<DevButton, DevButtonType>(key).RemoveAllListeners();
        }

        public void Render(DevModel model)
        {
            var canvas = GetUI<DevPanel, DevPanelType>(DevPanelType.DevCanvas);
            // Scene shutdown can notify the model after the canvas has been destroyed.
            if (canvas == null)
                return;

            canvas.IsEnabled = model.IsEnabled;
            SetPanelVisible(DevPanelType.DevContent, model.ContentVisible);
            SetPanelVisible(DevPanelType.ActionsPanel, model.ActionsVisible);
            SetPanelVisible(DevPanelType.LogPanel, model.LogsVisible);
            SetPanelVisible(DevPanelType.MonitorPanel, model.MonitorVisible);
            SetButtonSelected(DevButtonType.DevToggleButton, model.ContentVisible);
            SetButtonSelected(DevButtonType.ActionsToggleButton, model.ActionsVisible);
            SetButtonSelected(DevButtonType.LogsToggleButton, model.LogsVisible);
            SetButtonSelected(DevButtonType.MonitorToggleButton, model.MonitorVisible);
            GetUI<DevButton, DevButtonType>(DevButtonType.FinishRumbleDebugButton)
                .SetActive(model.FinishRumbleAvailable);

            _input.interactable = model.InputEnabled;
            _input.blocksRaycasts = model.InputEnabled;
            _actionsScroll.enabled = model.InputEnabled;
            _logScroll.enabled = model.InputEnabled;
            if (!model.InputEnabled)
            {
                _actionsScroll.StopMovement();
                _logScroll.StopMovement();
            }
        }

        private void SetPanelVisible(DevPanelType panel, bool visible)
            => GetUI<DevPanel, DevPanelType>(panel).IsEnabled = visible;

        private void SetButtonSelected(DevButtonType button, bool selected)
            => GetUI<DevButton, DevButtonType>(button).SetSelected(selected);
    }
}
