using System;
using Scripts.Constants;
using Scripts.Features.Rumble;

namespace Scripts.Features.HomeScreen
{
    public interface IHomeScreenService
    {
        event Action Changed;
        event Action<int> StateRequested;
        event Action<EquipmentType> InventoryRequested;
        event Action MainActionRequested;
        HomeScreenType Type { get; }
        bool InputEnabled { get; }
        void Open();
        void Close();
        void SetState(int request, HomeScreenType type, bool mainActionEnabled, bool inputEnabled,
            RumbleStatus? rumbleStatus = null);
        void RequestInventory(EquipmentType type);
        void RequestMainAction();
    }
}
