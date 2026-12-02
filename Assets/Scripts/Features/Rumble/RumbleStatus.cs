using System.Collections.Generic;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.Rumble
{
    public enum RumbleStatusType
    {
        Ready,
        Rumbling,
        ResultReady,
        ReconnectRequired
    }

    public readonly struct RumbleStatus
    {
        public RumbleStatusType Type { get; }
        public bool HasUnreceivedRumble { get; }
        public IReadOnlyList<EquippedItemData> Equipment { get; }
        public bool CanStart => Type == RumbleStatusType.Ready && Equipment.Count == 3;

        public RumbleStatus(RumbleStatusType type, bool hasUnreceivedRumble,
            IReadOnlyList<EquippedItemData> equipment)
        {
            Type = type;
            HasUnreceivedRumble = hasUnreceivedRumble;
            Equipment = equipment;
        }
    }
}
