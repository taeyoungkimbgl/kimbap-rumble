using UnityEngine;

namespace Scripts.Features.ResultScreen
{
    public sealed class ResultScreenRewardContext
    {
        public string Name { get; }
        public Sprite Icon { get; }
        public ResultScreenRewardContext(string name, Sprite icon) { Name = name; Icon = icon; }
    }
}
