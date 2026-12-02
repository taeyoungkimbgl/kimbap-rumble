using System;
using Scripts.Constants;

namespace Scripts.Features.InventoryScreen
{
    public interface IInventoryScreenService
    {
        event Action Changed;
        event Action LoadFailed;
        event Action EquipFailed;

        bool CanEquip { get; }

        void Open(EquipmentType category);
        void Close();
        void SelectCategory(EquipmentType category);
        void SelectEquipment(string equipmentId, EquipmentType category);
        void Retry();
        void Equip();
        void RefreshIfNeeded();
    }
}
