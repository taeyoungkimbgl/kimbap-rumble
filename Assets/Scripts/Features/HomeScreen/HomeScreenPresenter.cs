using System;
using VContainer.Unity;
using VContainer;

namespace Scripts.Features.HomeScreen
{
    public sealed class HomeScreenPresenter : IStartable, IDisposable
    {
        [Inject] HomeScreenModel _model;
        [Inject] HomeScreenView _view;
        [Inject] IHomeScreenService _service;
        public void Start()
        {
            _model.Changed += Render;
            _view.EquipmentRequested += _service.RequestInventory;
            _view.MainActionRequested += _service.RequestMainAction;
            Render();
        }
        private void Render()
        {
            _view.SetVisible(_model.IsOpen);
            _view.RenderState(_model.Type, _model.MainActionEnabled, _model.InputEnabled,
                _model.RumbleStatus?.HasUnreceivedRumble == true);
        }
        public void Dispose()
        {
            _model.Changed -= Render;
            _view.EquipmentRequested -= _service.RequestInventory;
            _view.MainActionRequested -= _service.RequestMainAction;
        }
    }
}
