using System;
using System.Threading;
using System.Threading.Tasks;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Scenes.SystemScene
{
    public interface ISystemSceneService
    {
        event Action<OnlineTimeStatus> OnlineTimeStatusChanged;

        PlayerSettingsData StartupPlayerSettings { get; }
        OnlineTimeStatus TimeStatus { get; }
        bool IsLogicalUtcAvailable { get; }
        Task<bool> RefreshOnlineUtcAsync(CancellationToken cancellationToken);
        long GetCurrentLogicalUtcSeconds();
        bool SaveLogicalUtc();
    }
}
