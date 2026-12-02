using System.Collections.Generic;

namespace Scripts.Features.RewardReceipt
{
    public sealed class RewardReceiptResult
    {
        public long PhotoId { get; }
        public string PhotoVariantId { get; }
        public IReadOnlyList<string> RewardEquipmentIds { get; }

        public RewardReceiptResult(long photoId, string photoVariantId, IReadOnlyList<string> rewardEquipmentIds)
        {
            PhotoId = photoId;
            PhotoVariantId = photoVariantId;
            RewardEquipmentIds = rewardEquipmentIds;
        }
    }
}
