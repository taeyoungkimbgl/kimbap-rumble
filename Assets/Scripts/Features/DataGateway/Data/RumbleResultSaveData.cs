using System;

namespace Scripts.Features.DataGateway.Data
{
    public sealed class RumbleResultSaveData
    {
        public Guid RumbleId { get; }
        public long ConfirmedUtcSeconds { get; }

        public RumbleResultSaveData(Guid rumbleId, long confirmedUtcSeconds)
        {
            RumbleId = rumbleId;
            ConfirmedUtcSeconds = confirmedUtcSeconds;
        }
    }
}
