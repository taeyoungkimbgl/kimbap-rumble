using System;
using Scripts.Constants;
using Scripts.Features.Rumble;
using VContainer;

namespace Scripts.Features.HomeScreen
{
    public sealed class HomeScreenServiceImpl : IHomeScreenService
    {
        [Inject] HomeScreenModel _model;
        public event Action Changed { add => _model.Changed += value; remove => _model.Changed -= value; }
        public event Action<int> StateRequested;
        public event Action<EquipmentType> InventoryRequested;
        public event Action MainActionRequested;
        public HomeScreenType Type => _model.Type;
        public bool InputEnabled => _model.InputEnabled;
        public void Open() { _model.Open(); StateRequested?.Invoke(_model.Request); }
        public void Close() => _model.Close();
        public void SetState(int request, HomeScreenType type, bool mainActionEnabled, bool inputEnabled,
            RumbleStatus? rumbleStatus = null)
            => _model.SetState(request, type, mainActionEnabled, inputEnabled, rumbleStatus);

        public void RequestInventory(EquipmentType type)
        {
            if (_model.IsOpen && _model.InputEnabled)
                InventoryRequested?.Invoke(type);
        }

        public void RequestMainAction()
        {
            if (!_model.IsOpen || !_model.MainActionEnabled)
                return;

            if (Type == HomeScreenType.LoadFailed)
                Open();
            else
                MainActionRequested?.Invoke();
        }
    }
}
