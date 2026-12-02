using System;

namespace Scripts.Features.RewardReceipt
{
    public interface IRewardReceiptService
    {
        RewardReceiptResult Receive(Guid rumbleId, long confirmedUtcSeconds);
    }
}
