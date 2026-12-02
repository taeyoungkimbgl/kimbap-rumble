using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Scripts.Features.ResultScreen
{
    public sealed class ResultScreenContext
    {
        public long PhotoId { get; }
        public Texture Photo { get; }
        public IReadOnlyList<ResultScreenRewardContext> Rewards { get; }
        public ResultScreenContext(long photoId, Texture photo, IReadOnlyList<ResultScreenRewardContext> rewards)
        {
            if (rewards.Count > 6) throw new ArgumentOutOfRangeException(nameof(rewards));
            PhotoId = photoId;
            Photo = photo;
            Rewards = rewards.ToArray();
        }
    }
}
