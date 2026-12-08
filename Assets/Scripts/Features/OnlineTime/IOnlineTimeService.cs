using System;
using System.Threading;
using System.Threading.Tasks;

namespace Scripts.Features.OnlineTime
{
    public interface IOnlineTimeService
    {
        event Action<OnlineTimeStatus> OnlineTimeStatusChanged;

        OnlineTimeStatus TimeStatus { get; }
        bool IsLogicalUtcAvailable { get; }
        Task<bool> RefreshOnlineUtcAsync(CancellationToken cancellationToken);
        long GetCurrentLogicalUtcSeconds();
        bool SaveLogicalUtc();
        void ResetOnlineTime();
    }
}
