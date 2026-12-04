using Assets.Scripts.Common.UI.Base;
using TMPro;
using UnityEngine;

namespace Scripts.Features.Dev.Components
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class DevText : BaseText<DevTextType>
    {
    }
}
