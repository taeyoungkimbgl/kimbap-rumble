using TMPro;
using UnityEngine;

namespace Scripts.Features.InventoryScreen.Components
{
    public class InventoryScreenTab : InventoryScreenButton
    {
        [SerializeField] private TextMeshProUGUI _label;

        public void SetLabel(string text) => _label.text = text;
    }
}
