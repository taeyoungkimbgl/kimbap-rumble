using System;
using Scripts.Features.RewardReceipt;

namespace Scripts.Features.ResultScreen
{
    public interface IResultScreenService
    {
        event Action Changed;
        event Action<int, Guid, long> PreparationRequested;
        ResultScreenType Type { get; }
        bool CanPrepare { get; }
        long PhotoId { get; }
        void Open(Guid rumbleId, long confirmedUtcSeconds);
        void Resume();
        void Close();
        void Reset();
        void Retry();
        void Prepare(int request, RewardReceiptResult receipt);
        void Complete(int request, ResultScreenContext context);
        void Fail(int request, bool saveFailed);
    }
}
