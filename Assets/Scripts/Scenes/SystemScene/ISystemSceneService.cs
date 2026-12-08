using System.Threading;
using System.Threading.Tasks;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Scenes.SystemScene
{
    public interface ISystemSceneService
    {
        PlayerSettingsData StartupPlayerSettings { get; }
        Task PrepareGameAsync(CancellationToken cancellationToken);
        Task LoadGameSceneAsync(CancellationToken cancellationToken);
        void SaveLogicalUtcOnPause();
        Task RefreshOnlineTimeOnResumeAsync();
        void Shutdown();
    }
}
