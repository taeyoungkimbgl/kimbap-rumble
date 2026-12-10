using Scripts.Features.DataGateway;
using VContainer;
using VContainer.Unity;

namespace Scripts.Features.GameSettings
{
    internal sealed class GameSettingsPresenter : IInitializable
    {
        [Inject] IDataGatewayService _dataGateway;
        [Inject] IGameSettingsService _settings;

        public void Initialize() => _settings.Initialize(_dataGateway.ReadPlayerSettings());
    }
}
