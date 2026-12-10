using System;
using System.Collections.Generic;
using System.Threading;
using Scripts.Common.Core.StateMachine;
using Scripts.Common.Log;
using Scripts.Constants;
using Scripts.Features.GameAudio;
using Scripts.Features.GameSettings;
using Scripts.Features.Localization;
using Scripts.Features.Dev;
using Scripts.Features.Footer;
using Scripts.Features.Header;
using Scripts.Features.HomeScreen;
using Scripts.Features.CommonPopup;
using Scripts.Features.ResultScreen;
using Scripts.Features.Rumble;
using Scripts.Features.OnlineTime;
using UnityEngine;
using VContainer;
using Scripts.Scenes.GameScene.StateMachine.Service;

namespace Scripts.Scenes.GameScene.StateMachine.ScreenState
{
    public class HomeScreenState : IState<ScreenStateType>
    {
        [Inject] IGameAudioService _audio;
        [Inject] IGameSettingsService _settings;
        [Inject] ILocalizationService _localization;
        [Inject] IHeaderService _header;
        [Inject] IFooterService _footer;
        [Inject] IHomeScreenService _home;
        [Inject] ICommonPopupService _popup;
        [Inject] IStateMachineService _navigation;
        [Inject] StateMachineModel _model;
        [Inject] ILogService _log;
        [Inject] IOnlineTimeService _time;
        [Inject] IRumbleService _rumble;
        [Inject] IResultScreenService _result;
        [Inject] IDevService _dev;

        private HomeScreenType _homeType;
        private RumbleStatus? _rumbleStatus;
        private int _request;
        private bool _actionPending;
        private double _nextProgressCheck;

        public ScreenStateType StateId => ScreenStateType.Home;

        public void Enter()
        {
            _header.SetInputEnabled(false);
            _header.Apply("Kimbap Rumble", false);
            _model.AlbumPage = 1;
            _model.ResumeResult = false;
            _model.VerifiedRumble = null;
            _homeType = HomeScreenType.Loading;
            _home.Changed += OnHomeChanged;
            _home.StateRequested += OnStateRequested;
            _home.InventoryRequested += OnInventoryRequested;
            _home.MainActionRequested += OnMainActionRequested;
            _dev.FinishRumbleRequested += OnFinishRumbleRequested;
            _time.OnlineTimeStatusChanged += OnOnlineTimeStatusChanged;
            _home.Open();
        }

        public void Update()
        {
            if (_home.Type != HomeScreenType.Running || Time.unscaledTimeAsDouble < _nextProgressCheck)
                return;

            _nextProgressCheck = Time.unscaledTimeAsDouble + 1;
            RefreshStatus();
        }

        public void Exit()
        {
            _footer.DiscardScreen();
            _popup.Close();
            _request = 0;
            _actionPending = false;
            _rumbleStatus = null;
            _header.SetInputEnabled(false);
            _home.Changed -= OnHomeChanged;
            _home.StateRequested -= OnStateRequested;
            _home.InventoryRequested -= OnInventoryRequested;
            _home.MainActionRequested -= OnMainActionRequested;
            _dev.FinishRumbleRequested -= OnFinishRumbleRequested;
            _dev.SetFinishRumbleAvailable(false);
            _time.OnlineTimeStatusChanged -= OnOnlineTimeStatusChanged;
            _home.Close();
        }

        private void OnStateRequested(int request)
        {
            _request = request;
            _rumbleStatus = null;
            RefreshStatus();
        }

        private void OnOnlineTimeStatusChanged(OnlineTimeStatus status)
        {
            if (!_actionPending && _home.Type != HomeScreenType.LoadFailed)
                RefreshStatus();
        }

        private void RefreshStatus()
        {
            try
            {
                long? utc = _time.IsLogicalUtcAvailable ? _time.GetCurrentLogicalUtcSeconds() : null;
                PresentStatus(_rumble.ReadRumbleStatus(utc));
            }
            catch (Exception exception)
            {
                ShowLoadFailure(exception);
            }
        }

        private void PresentStatus(RumbleStatus status, bool saveFailed = false)
        {
            _rumbleStatus = status;
            var type = status.Type switch
            {
                RumbleStatusType.Ready when saveFailed => HomeScreenType.StartFailed,
                RumbleStatusType.Ready when status.CanStart => HomeScreenType.Ready,
                RumbleStatusType.Ready => HomeScreenType.NotReady,
                RumbleStatusType.Rumbling => HomeScreenType.Running,
                RumbleStatusType.ResultReady => HomeScreenType.ResultReady,
                _ when _time.TimeStatus == OnlineTimeStatus.Checking => HomeScreenType.Connecting,
                _ => HomeScreenType.ReconnectRequired
            };
            var actionEnabled = type switch
            {
                HomeScreenType.Ready or HomeScreenType.StartFailed => status.CanStart,
                HomeScreenType.ResultReady => _result.CanPrepare,
                HomeScreenType.ReconnectRequired => true,
                _ => false
            };
            _home.SetState(_request, type, actionEnabled, true, status);
        }

        private void ShowLoadFailure(Exception exception)
        {
            _log.Write(LogLevelType.ERROR, "Rumble", nameof(HomeScreenState) + "." + nameof(ShowLoadFailure),
                "RumbleReadFailed", exception: exception);
            _rumbleStatus = null;
            _home.SetState(_request, HomeScreenType.LoadFailed, true, false);
        }

        private void OnHomeChanged()
        {
            var type = _home.Type;
            _dev.SetFinishRumbleAvailable(type == HomeScreenType.Running && _home.InputEnabled);
            var available = _home.InputEnabled && type != HomeScreenType.Loading
                && type != HomeScreenType.LoadFailed && type != HomeScreenType.Starting;
            _footer.Apply(new FooterContext(FooterType.Home, "ALBUM", available, OpenAlbum,
                _localization.GetText("ui.home.settings"), available, OpenSettings));
            _header.SetInputEnabled(_home.InputEnabled);
            if (type == HomeScreenType.Loading || type == HomeScreenType.Starting
                || type == HomeScreenType.Connecting) _popup.CloseMessage();
            else if (type != _homeType && type == HomeScreenType.LoadFailed)
                _popup.Show(new MessagePopupContext("Couldn't load your Rumble", "Please try again.", "Retry", RetryHome, leftLabel: "Close", leftAction: _audio.PlayUiClick));
            else if (type != _homeType && type == HomeScreenType.StartFailed)
                _popup.Show(new MessagePopupContext("Couldn't start your Rumble", "Please try again.", "OK", rightAction: _audio.PlayUiClick));
            _homeType = type;
        }

        private void OnInventoryRequested(EquipmentType category)
        {
            _model.InventoryCategory = category;
            _navigation.ChangeScreenState(ScreenStateType.Inventory);
            _audio.PlayUiClick();
            RecordAction("OpenInventory", $"Category={category} Destination=Inventory");
        }

        private void OnFinishRumbleRequested()
        {
            if (_home.Type != HomeScreenType.Running || !_home.InputEnabled)
                return;

            _audio.PlayUiClick();
            var pressedAt = Time.unscaledTimeAsDouble;
            if (!_time.IsLogicalUtcAvailable)
            {
                RefreshStatus();
                return;
            }

            try
            {
                var utc = _time.GetCurrentLogicalUtcSeconds();
                if (_rumble.FinishRumbleDebug(utc))
                {
                    _nextProgressCheck = pressedAt + 1;
                    return;
                }
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Rumble",
                    nameof(HomeScreenState) + "." + nameof(OnFinishRumbleRequested),
                    "EarlyCompletionFailed", exception: exception);
            }

            RefreshStatus();
        }

        private async void OnMainActionRequested()
        {
            var type = _home.Type;
            var request = _request;
            var reconnect = type == HomeScreenType.ReconnectRequired;
            if (type != HomeScreenType.ResultReady)
                _audio.PlayUiClick();
            _actionPending = true;
            _home.SetState(request, HomeScreenType.Connecting, false, reconnect, _rumbleStatus);

            try
            {
                var confirmed = await _time.RefreshOnlineUtcAsync(CancellationToken.None);
                if (request != _request)
                    return;

                if (!confirmed || !_time.IsLogicalUtcAvailable || reconnect)
                {
                    RefreshStatus();
                    return;
                }

                var utc = _time.GetCurrentLogicalUtcSeconds();
                if (type == HomeScreenType.ResultReady)
                {
                    var verified = _rumble.VerifyResult(utc);
                    if (verified.HasValue && _result.CanPrepare)
                    {
                        _model.VerifiedRumble = verified.Value;
                        _navigation.ChangeScreenState(ScreenStateType.Result);
                        _audio.PlayUiClick();
                        RecordAction("ViewResult", "Result=Requested Destination=Result");
                    }
                    else
                    {
                        RefreshStatus();
                    }
                    return;
                }

                _home.SetState(request, HomeScreenType.Starting, false, false, _rumbleStatus);
                var start = _rumble.StartRumble(utc);
                PresentStatus(start.Status, start.SaveFailed);
            }
            catch (OperationCanceledException)
            {
                // Scope shutdown cancelled the refresh.
            }
            catch (Exception exception)
            {
                if (request == _request)
                    ShowLoadFailure(exception);
            }
            finally
            {
                if (request == _request)
                    _actionPending = false;
            }
        }

        private void OpenAlbum()
        {
            _model.AlbumPage = 1;
            _navigation.ChangeScreenState(ScreenStateType.Album);
            _audio.PlayUiClick();
            RecordAction("OpenAlbum", "Destination=Album");
        }

        private void OpenSettings()
        {
            ShowSettings();
            _audio.PlayUiClick();
            RecordAction("OpenSettings", $"Mute={_settings.Mute}");
        }

        private void ShowSettings()
        {
            _popup.Show(CommonPopupContext.ForSettings(
                _localization.GetText("ui.settings.title"),
                _localization.GetText("ui.settings.mute"),
                _settings.Mute,
                () => ChangeMute(!_settings.Mute),
                _localization.GetText("ui.button.close"),
                CloseSettings));
        }

        private void CloseSettings()
        {
            _popup.Close();
            _audio.PlayUiClick();
            RecordAction("CloseSettings", $"Mute={_settings.Mute}");
        }

        private void ChangeMute(bool mute, bool retry = false)
        {
            var operation = _log.BeginOperation("Settings",
                nameof(HomeScreenState) + "." + nameof(ChangeMute),
                retry ? "RetrySaveMute" : "SaveMute", "GameScene",
                new Dictionary<string, object>
                {
                    ["RequestedMute"] = mute,
                    ["PreviousMute"] = _settings.Mute
                });
            try
            {
                _settings.SetMute(mute);
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception,
                    new Dictionary<string, object> { ["RestoredMute"] = _settings.Mute });
                _audio.PlayUiClick();
                ShowSettingsSaveFailure(mute);
                return;
            }

            operation.Complete(attributes:
                new Dictionary<string, object> { ["Mute"] = _settings.Mute });
            _audio.PlayUiClick();
            ShowSettings();
        }

        private void ShowSettingsSaveFailure(bool requestedMute)
        {
            _popup.Show(CommonPopupContext.ForMessage(
                _localization.GetText("ui.settings.save_title"),
                _localization.GetText("ui.settings.save_message"),
                _localization.GetText("ui.button.retry"),
                () => ChangeMute(requestedMute, retry: true),
                leftLabel: _localization.GetText("ui.button.close"),
                leftAction: ReturnToSettings,
                closeOnRight: false,
                closeOnLeft: false));
        }

        private void ReturnToSettings()
        {
            ShowSettings();
            _audio.PlayUiClick();
            RecordAction("CloseSettingsSaveFailure", $"Mute={_settings.Mute}");
        }

        private void RetryHome()
        {
            _home.Open();
            _audio.PlayUiClick();
            RecordAction("RetryHome", "Result=Requested");
        }

        private void RecordAction(string action, string detail)
        {
            _log.Write(LogLevelType.INFO, "UI", nameof(HomeScreenState) + "." + action,
                "Requested", detail);
        }
    }
}
