using System;
using System.Collections.Generic;
using Scripts.Common.Features.Config;
using Scripts.Common.Log;
using Scripts.Scenes.GameScene.StateMachine;
using Scripts.Scenes.SystemScene;
using Scripts.Features.Dev;
using Scripts.Features.Footer;
using Scripts.Features.OnlineTime;
using Scripts.Features.CommonPopup;
using Scripts.Features.PhotoComposition;
using Scripts.Features.ResultScreen;
using Scripts.Features.RewardReceipt;
using VContainer;
using VContainer.Unity;
using Scripts.Scenes.GameScene.StateMachine.Service;

namespace Scripts.Scenes.GameScene
{
    public class GameScenePresenter : IInitializable, IStartable, IDisposable
    {
        [Inject] ILogService _log;
        [Inject] IConfigService _configService;
        [Inject] GameSceneModel _model;
        [Inject] ISystemSceneService _systemSceneService;
        [Inject] IOnlineTimeService _onlineTime;
        [Inject] IGameSceneService _service;
        [Inject] IStateMachineService _stateMachineService;
        [Inject] ICommonPopupService _commonPopupService;
        [Inject] IFooterService _footer;
        [Inject] IDevService _devService;
        [Inject] GameSceneView _view;
        [Inject] IResultScreenService _result;
        [Inject] IRewardReceiptService _receipt;
        [Inject] IPhotoCompositionService _photos;

        public void Initialize()
        {
            var settings = _systemSceneService.StartupPlayerSettings;
            _model.StartupPlayerSettings = settings;
            _service.SetMute(settings.Mute);
            _result.PreparationRequested += OnResultPreparationRequested;
            _onlineTime.OnlineTimeStatusChanged += OnOnlineTimeStatusChanged;
            _stateMachineService.ScreenChanging += OnScreenChanging;
            _stateMachineService.ScreenChanged += OnScreenChanged;
            _stateMachineService.ScreenChangeFailed += OnScreenChangeFailed;
            _commonPopupService.VisibilityChanged += SetModalBlocked;
            SetModalBlocked(_commonPopupService.IsVisible);
        }

        public void Start()
        {
            var operation = _log.BeginOperation("App", "GameScenePresenter.Start",
                "Initialize", "GameScene");
            try
            {
                var bootMode = _configService.Mode;
                _stateMachineService.ChangeGameState(GameStateType.RunInitialize);
                _photos.PrepareOwnedThumbnails();
                _stateMachineService.ChangeScreenState(ScreenStateType.Home);
                operation.Complete(attributes: new Dictionary<string, object>
                {
                    ["BootMode"] = bootMode.ToString()
                });
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
                throw;
            }
        }

        public void Dispose()
        {
            _result.PreparationRequested -= OnResultPreparationRequested;
            _onlineTime.OnlineTimeStatusChanged -= OnOnlineTimeStatusChanged;
            _stateMachineService.ScreenChanging -= OnScreenChanging;
            _stateMachineService.ScreenChanged -= OnScreenChanged;
            _stateMachineService.ScreenChangeFailed -= OnScreenChangeFailed;
            _commonPopupService.VisibilityChanged -= SetModalBlocked;
            _footer.DiscardScreen();
            _commonPopupService.Close();
        }

        private void OnScreenChanging()
        {
            _devService.SetScreenChanging(true);
            _footer.BeginScreenChange();
            _commonPopupService.Close();
        }

        private void OnScreenChanged(ScreenStateType _)
        {
            _footer.CompleteScreenChange();
            _devService.SetScreenChanging(false);
        }

        private void OnScreenChangeFailed(bool previousScreenKept)
        {
            _devService.SetScreenChanging(false);
            if (previousScreenKept)
            {
                _footer.CompleteScreenChange();
                return;
            }

            _footer.DiscardScreen();
            _commonPopupService.Close();
        }

        private void SetModalBlocked(bool blocked)
        {
            _devService.SetModalBlocked(blocked);
            _footer.SetModalBlocked(blocked);
            _view.SetModalBlocked(blocked);
        }

        private void OnResultPreparationRequested(int request, Guid rumbleId, long confirmedUtcSeconds)
        {
            RewardReceiptResult receipt;
            try
            {
                receipt = _receipt.Receive(rumbleId, confirmedUtcSeconds);
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Rewards",
                    nameof(GameScenePresenter) + "." + nameof(OnResultPreparationRequested),
                    "ReceiptFailed", $"RumbleId={rumbleId:D}", exception: exception);
                _result.Fail(request, saveFailed: true);
                return;
            }

            _result.Prepare(request, receipt);
        }

        void OnOnlineTimeStatusChanged(OnlineTimeStatus status)
        {
            _log.Write(new LogEntryData
            {
                Level = LogLevelType.INFO,
                Category = "Clock",
                Source = "GameScenePresenter.OnOnlineTimeStatusChanged",
                Event = "OnlineTimeStatusChanged",
                Scene = "GameScene",
                Attributes = new Dictionary<string, object>
                {
                    ["Status"] = status.ToString()
                }
            });
        }
    }
}
