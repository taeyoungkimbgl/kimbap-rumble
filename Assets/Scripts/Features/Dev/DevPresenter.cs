using System;
using Scripts.Common.Features.Config;
using Scripts.Features.GameAudio;
using Scripts.Features.Dev.Components;
using VContainer;
using VContainer.Unity;

namespace Scripts.Features.Dev
{
    public sealed class DevPresenter : IInitializable, IDisposable
    {
        [Inject] IGameAudioService _audio;
        [Inject] IConfigService _configService;
        [Inject] DevModel _model;
        [Inject] DevView _view;

        public void Initialize()
        {
            _model.IsEnabled = _configService.Mode == BootType.Develop;
            _model.Changed += Render;
            _view.ButtonClicked += OnButtonClicked;
            _view.BindButtons();
            Render();
        }

        public void Dispose()
        {
            _model.Changed -= Render;
            _view.ButtonClicked -= OnButtonClicked;
            _view.UnbindButtons();
        }

        private void Render() => _view.Render(_model);

        private void OnButtonClicked(DevButtonType button)
        {
            switch (button)
            {
                case DevButtonType.DevToggleButton:
                    _model.ToggleContent();
                    break;
                case DevButtonType.ActionsToggleButton:
                    _model.ToggleActions();
                    break;
                case DevButtonType.LogsToggleButton:
                    _model.ToggleLogs();
                    break;
                case DevButtonType.MonitorToggleButton:
                    _model.ToggleMonitor();
                    break;
                case DevButtonType.FinishRumbleDebugButton:
                    _model.RequestFinishRumble();
                    return;
            }
            _audio.PlayUiClick();
        }
    }
}
