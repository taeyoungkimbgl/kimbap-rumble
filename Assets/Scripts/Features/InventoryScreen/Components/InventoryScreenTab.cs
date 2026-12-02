using Assets.Scripts.Common.UI.Base;
using TMPro;
using UnityEngine;

namespace Scripts.Features.InventoryScreen.Components
{
    public class InventoryScreenTab : BaseTab<InventoryScreenTabType>
    {
        [SerializeField] private TextMeshProUGUI _label;

        public void SetLabel(string text) => _label.text = text;
    }

    public enum InventoryScreenTabType
    {
        Weapon = 0,
        Shield = 1,
        Accessory = 2,
    }
}
