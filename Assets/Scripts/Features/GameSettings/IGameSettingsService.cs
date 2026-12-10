using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.GameSettings
{
    public interface IGameSettingsService
    {
        bool Mute { get; }
        void Initialize(PlayerSettingsData settings);
        void SetMute(bool mute);
    }
}
