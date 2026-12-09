using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Scripts.Common.Features.Config;
using Scripts.Common.Log;
using Scripts.Features.DataGateway;
using Scripts.Features.DataGateway.Data;
using Scripts.Features.Localization;
using Scripts.Features.OnlineTime;
using Scripts.Scenes.GameScene;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.SystemScene
{
    public class SystemSceneServiceImpl : ISystemSceneService
    {
        const string GameScenePath = "Assets/Scenes/GameScene.unity";

        [Inject] SystemSceneModel _model;
        [Inject] IConfigService _config;
        [Inject] ILocalizationService _localization;
        [Inject] IDataGatewayService _dataGateway;
        [Inject] IOnlineTimeService _onlineTime;
        [Inject] LifetimeScope _scope;
        [Inject] CancellationTokenSource _scopeLifetime;
        [Inject] ILogService _log;

        public PlayerSettingsData StartupPlayerSettings => _model.StartupPlayerSettings
            ?? throw new InvalidOperationException("Player settings have not been restored.");

        public async Task PrepareSystemAsync(CancellationToken cancellationToken)
        {
            var bootMode = _config.Mode;
            if (!_localization.IsInitialized)
                throw new InvalidOperationException("Localization has not been initialized.");

            var saveRootPath = Application.persistentDataPath;
            if (bootMode == BootType.Develop)
                saveRootPath = Path.Combine(saveRootPath, "develop");
            _dataGateway.Initialize(Application.streamingAssetsPath, saveRootPath);

            var settings = _dataGateway.ReadPlayerSettings();
            var confirmed = await _onlineTime.RefreshOnlineUtcAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (confirmed)
                _onlineTime.SaveLogicalUtc();

            _model.StartupPlayerSettings = settings;
        }

        public async Task LoadGameSceneAsync(CancellationToken cancellationToken)
        {
            var operation = SceneManager.LoadSceneAsync(GameScenePath, LoadSceneMode.Single)
                ?? throw new InvalidOperationException($"Could not start loading '{GameScenePath}'.");
            await Awaitable.FromAsyncOperation(operation, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            var scene = SceneManager.GetSceneByPath(GameScenePath);
            if (!scene.isLoaded)
                throw new InvalidOperationException($"Scene '{GameScenePath}' did not load.");

            var gameScope = LifetimeScope.Find<GameSceneInstaller>(scene);
            if (gameScope == null || gameScope.Container == null || gameScope.Parent != _scope)
                throw new InvalidOperationException("GameScene did not inherit the SystemScene scope.");
        }

        public void SaveLogicalUtcOnPause() => SaveLogicalUtc("Pause");

        public Task RefreshOnlineTimeOnResumeAsync() => _onlineTime.RefreshOnlineUtcAsync(CancellationToken.None);

        public void Shutdown()
        {
            _scopeLifetime.Cancel();
            SaveLogicalUtc("Shutdown");
        }

        void SaveLogicalUtc(string operationName)
        {
            var operation = _log.BeginOperation("Clock", nameof(SystemSceneServiceImpl), operationName, "SystemScene");
            try
            {
                var saved = _dataGateway.IsInitialized && _onlineTime.SaveLogicalUtc();
                operation.Complete(saved ? "Succeeded" : "Skipped");
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
            }
        }
    }
}
