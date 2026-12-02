using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scripts.Features.ResultScreen
{
    public sealed class ResultScreenRewardView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _name;
        public void Render(ResultScreenRewardContext reward)
        { _icon.sprite = reward.Icon; _name.text = reward.Name; }
    }
}
