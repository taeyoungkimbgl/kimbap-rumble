using System;
using System.Collections.Generic;

namespace Scripts.Features.DataGateway.Data
{
    public sealed class ActiveRumbleData
    {
        public Guid RumbleId { get; }
        public long StartedUtcSeconds { get; }
        public long CompletesUtcSeconds { get; }
        public string WeaponId { get; }
        public string ShieldId { get; }
        public string AccessoryId { get; }
        public string LocationId { get; }
        public string PhotoVariantId { get; }
        public IReadOnlyList<string> RewardEquipmentIds { get; }
        public long? ReceivedUtcSeconds { get; }
        public long? AlbumPhotoId { get; }
        public bool IsReceived => ReceivedUtcSeconds.HasValue;

        public ActiveRumbleData(
            Guid rumbleId,
            long startedUtcSeconds,
            long completesUtcSeconds,
            string weaponId,
            string shieldId,
            string accessoryId,
            string locationId,
            string photoVariantId,
            IReadOnlyList<string> rewardEquipmentIds,
            long? receivedUtcSeconds = null,
            long? albumPhotoId = null)
        {
            RumbleId = rumbleId;
            StartedUtcSeconds = startedUtcSeconds;
            CompletesUtcSeconds = completesUtcSeconds;
            WeaponId = weaponId;
            ShieldId = shieldId;
            AccessoryId = accessoryId;
            LocationId = locationId;
            PhotoVariantId = photoVariantId;
            RewardEquipmentIds = rewardEquipmentIds;
            ReceivedUtcSeconds = receivedUtcSeconds;
            AlbumPhotoId = albumPhotoId;
        }
    }
}
