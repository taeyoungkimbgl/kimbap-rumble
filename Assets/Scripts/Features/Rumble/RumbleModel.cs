using System;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.Rumble
{
    public sealed class RumbleModel
    {
        internal ActiveRumbleData PendingStart { get; set; }
        internal Guid? LastObservedRumbleId { get; set; }
    }
}
