using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Scripts.Common.Features.Config;
using Scripts.Common.Log;
using Scripts.Features.DataGateway;
using Scripts.Features.Localization;
using seiko.framework.bases.utils;
using seiko.framework.gyomu.constant;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.SystemScene
{
    public class SystemScenePresenter : IStartable, IDisposable
    {
        [Inject] ConfigPresenter _configPresenter;
        [Inject] IDataGatewayService _dataGatewayService;
        [Inject] SystemSceneModel _model;
        [Inject] SystemSceneServiceImpl _systemSceneService;
        [Inject] LocalizationServiceImpl _localizationService;
        [Inject] SystemSceneView _view;
        [Inject] LogPresenter _logPresenter;
        [Inject] ILogService _log;

        CancellationTokenSource _startupLifetime;
        CancellationTokenSource _resumeTimeLifetime;
        bool _startupCompleted;
        bool _disposed;

        public void Start()
        {
            _logPresenter.Initialize();
            _view.ApplicationQuitting += OnApplicationQuitting;
            BeginStartup(retry: false);
        }

        internal void RetryStartup()
        {
            BeginStartup(retry: true);
        }

        void BeginStartup(bool retry)
        {
            var operation = _log.BeginOperation("App", "SystemScenePresenter.Start",
                retry ? "RetryStartup" : "Initialize", "SystemScene");
            _ = InitializeAndLoadGameSceneAsync(operation, retry);
        }

        async Task InitializeAndLoadGameSceneAsync(LogOperationContext operation, bool retry)
        {
            var stage = "RetryCleanup";
            CancellationToken cancellationToken = default;

            try
            {
                if (retry)
                {
                    StopStartupNotifications();
                    _dataGatewayService.Dispose();
                    _model.StartupPlayerSettings = null;
                    _systemSceneService.ResetOnlineTime();
                }

                _startupLifetime = new CancellationTokenSource();
                cancellationToken = _startupLifetime.Token;

                stage = "Messages";
                MessageUtil.InstallMessageFile();
                _localizationService.Initialize(Application.streamingAssetsPath);

                stage = "BootMode";
                _configPresenter.Initialize();

                stage = "DataGateway";
                _dataGatewayService.Initialize(
                    Application.streamingAssetsPath,
                    Application.persistentDataPath);

                stage = "PlayerSettings";
                var settings = _dataGatewayService.ReadPlayerSettings();
                _model.StartupPlayerSettings = settings;
                _log.Write(new LogEntryData
                {
                    Level = LogLevelType.INFO,
                    Category = "Settings",
                    Source = "SystemScenePresenter.InitializeAndLoadGameSceneAsync",
                    Event = "PlayerSettingsRestored",
                    Scene = "SystemScene",
                    OperationId = operation.OperationId,
                    Result = "Succeeded",
                    Attributes = new Dictionary<string, object>
                    {
                        ["Mute"] = settings.Mute,
                        ["GuideCompleted"] = settings.GuideCompleted,
                        ["WindowMode"] = settings.WindowMode,
                        ["WindowWidth"] = settings.WindowWidth,
                        ["WindowHeight"] = settings.WindowHeight
                    }
                });

                stage = "Clock";
                var clockConfirmed = await _systemSceneService.RefreshOnlineUtcAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                if (clockConfirmed)
                {
                    stage = "SaveClock";
                    _systemSceneService.SaveLogicalUtc();
                }

                stage = "LifecycleNotifications";
                _view.ApplicationPaused += OnApplicationPaused;
                _view.ApplicationResumed += OnApplicationResumed;

                stage = "GameScene";
                var sceneName = AppConstants.GAME_SCENE;
                var loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single)
                    ?? throw new InvalidOperationException($"Could not request loading the scene '{sceneName}'.");
                await Awaitable.FromAsyncOperation(loadOperation, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                var activeScene = SceneManager.GetActiveScene();
                if (!activeScene.isLoaded || activeScene.name != sceneName)
                    throw new InvalidOperationException($"The scene '{sceneName}' did not finish loading.");

                _startupCompleted = true;
                operation.Complete(attributes: new Dictionary<string, object>
                {
                    ["Destination"] = sceneName,
                    ["ClockConfirmed"] = clockConfirmed
                });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Scope disposal has already ended startup.
            }
            catch (Exception exception)
            {
                var databaseStage = (exception as DataGatewayException)?.InitializationStage;
                var attributes = new Dictionary<string, object> { ["Stage"] = stage };
                if (databaseStage != null)
                    attributes["DataGatewayStage"] = databaseStage;

                operation.Complete("Failed", LogLevelType.ERROR, exception, attributes);

                var message = stage switch
                {
                    "Messages" => SystemSceneView.TextLoadFailed,
                    "DataGateway" when databaseStage is "OpenMaster" or "ValidateMaster" => SystemSceneView.ContentLoadFailed,
                    "DataGateway" when databaseStage == "ValidateSave" => SystemSceneView.SaveLoadFailed,
                    "PlayerSettings" => SystemSceneView.SaveLoadFailed,
                    _ => SystemSceneView.StartupFailed
                };
                _view.ShowStartupFailure(message);
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            var operation = _log.BeginOperation("App", "SystemScenePresenter.Dispose",
                "Shutdown", "SystemScene");

            _view.ApplicationQuitting -= OnApplicationQuitting;
            StopStartupNotifications();

            string clockSaveResult;
            Exception failure = null;
            try
            {
                clockSaveResult = _startupCompleted && _systemSceneService.SaveLogicalUtc() ? "Succeeded" : "Skipped";
            }
            catch (Exception exception)
            {
                clockSaveResult = "Failed";
                failure = exception;
            }

            try
            {
                _dataGatewayService.Dispose();
            }
            catch (Exception exception)
            {
                failure = failure == null ? exception : new AggregateException(failure, exception);
            }
            finally
            {
                var attributes = new Dictionary<string, object> { ["ClockSave"] = clockSaveResult };
                if (clockSaveResult == "Skipped")
                    attributes["ClockSaveReason"] = _startupCompleted ? "ClockUnconfirmed" : "StartupIncomplete";

                operation.Complete(
                    failure == null ? "Succeeded" : "Failed",
                    failure == null ? LogLevelType.INFO : LogLevelType.ERROR,
                    failure, attributes);
                _logPresenter.Dispose();
            }
        }

        void OnApplicationPaused()
        {
            if (!_startupCompleted)
                return;

            _log.Write(LogLevelType.INFO, "App", "SystemScenePresenter.OnApplicationPaused", "Paused");
            CancelResumeTimeRefresh();

            var operation = _log.BeginOperation("Clock", "SystemScenePresenter.OnApplicationPaused",
                "PauseClockSave", "SystemScene");
            try
            {
                if (_systemSceneService.SaveLogicalUtc())
                {
                    operation.Complete();
                }
                else
                {
                    operation.Complete("Skipped", attributes: new Dictionary<string, object>
                    {
                        ["Reason"] = "ClockUnconfirmed"
                    });
                }
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
            }
        }

        void OnApplicationResumed()
        {
            if (!_startupCompleted)
                return;

            _log.Write(LogLevelType.INFO, "App", "SystemScenePresenter.OnApplicationResumed", "Resumed");
            _resumeTimeLifetime = new CancellationTokenSource();
            _ = RefreshTimeAfterResumeAsync(_resumeTimeLifetime.Token);
        }

        async Task RefreshTimeAfterResumeAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _systemSceneService.RefreshOnlineUtcAsync(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // A new pause or scope disposal ended this refresh.
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Clock", "SystemScenePresenter.RefreshTimeAfterResumeAsync",
                    "ResumeClockRefreshFailed", exception: exception);
            }
        }

        void StopStartupNotifications()
        {
            _view.ApplicationPaused -= OnApplicationPaused;
            _view.ApplicationResumed -= OnApplicationResumed;

            if (_startupLifetime != null)
            {
                _startupLifetime.Cancel();
                _startupLifetime.Dispose();
                _startupLifetime = null;
            }

            CancelResumeTimeRefresh();
        }

        void CancelResumeTimeRefresh()
        {
            if (_resumeTimeLifetime == null)
                return;

            _resumeTimeLifetime.Cancel();
            _resumeTimeLifetime.Dispose();
            _resumeTimeLifetime = null;
        }

        void OnApplicationQuitting()
        {
            _log.Write(LogLevelType.INFO, "App", "SystemScenePresenter.OnApplicationQuitting", "QuitRequested");
            Dispose();
        }
    }
}
