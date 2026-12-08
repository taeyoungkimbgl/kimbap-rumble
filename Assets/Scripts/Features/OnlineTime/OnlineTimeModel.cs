using System;

namespace Scripts.Features.OnlineTime
{
    internal sealed class OnlineTimeModel
    {
        public OnlineTimeStatus TimeStatus { get; set; }
        public (DateTimeOffset Utc, double MonotonicSeconds)? Reference { get; set; }
        public int RefreshRequest { get; set; }
        public bool HasUnresolvedRefreshFailure { get; set; }
    }
}
