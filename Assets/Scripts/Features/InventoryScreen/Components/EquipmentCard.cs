using Scripts.Constants;
using Scripts.Features.CommonUI.EquipmentUI;
using TMPro;
using UnityEngine;

namespace Scripts.Features.InventoryScreen.Components
{
    public class EquipmentCard : BaseEquipmentUI<EquipmentType>
    {
        [SerializeField] private GameObject _selectionFrame;
        [SerializeField] private GameObject _equippedBadge;
        [SerializeField] private TextMeshProUGUI _equippedBadgeLabel;

        public void SetEquipped(bool equipped) => _equippedBadge.SetActive(equipped);

        public void SetEquippedLabel(string text) => _equippedBadgeLabel.text = text;

        public bool IsSelected => _selectionFrame.activeSelf;

        public void SetSelected(bool selected)
        {
            _selectionFrame.SetActive(selected);
        }
    }
}
