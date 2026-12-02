using System;

namespace Scripts.Features.Rumble
{
    public interface IRumbleService
    {
        RumbleStatus ReadRumbleStatus(long? logicalUtcSeconds);
        (RumbleStatus Status, bool SaveFailed) StartRumble(long confirmedUtcSeconds);
        (Guid RumbleId, long ConfirmedUtcSeconds)? VerifyResult(long confirmedUtcSeconds);
    }
}
