using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Scripts.Features.DataGateway;
using Scripts.Common.Log;
using VContainer;
using Scripts.Features.DataGateway.Data;
using Scripts.Scenes.SystemScene.Modules;

namespace Scripts.Scenes.SystemScene
{
    public class SystemSceneServiceImpl : ISystemSceneService
    {
        [Inject] ILogService _log;

        [Inject] SystemSceneModel _model;
        [Inject] IDataGatewayService _dataGatewayService;
        [Inject] NtpTimeReader _ntpTimeReader;

        (DateTimeOffset Utc, double MonotonicSeconds)? _onlineTimeReference;
        int _refreshRequest;

        public PlayerSettingsData StartupPlayerSettings => _model.StartupPlayerSettings
            ?? throw new InvalidOperationException("Player settings have not been restored.");

        public event Action<OnlineTimeStatus> OnlineTimeStatusChanged;

        public OnlineTimeStatus TimeStatus { get; private set; }
        public bool IsLogicalUtcAvailable => TimeStatus == OnlineTimeStatus.Confirmed;

        public async Task<bool> RefreshOnlineUtcAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var request = ++_refreshRequest;
            _onlineTimeReference = null;
            SetTimeStatus(OnlineTimeStatus.Checking);

            var operation = _log.BeginOperation("Clock", "SystemSceneServiceImpl.RefreshOnlineUtcAsync",
                "OnlineTime", "SystemScene");
            (DateTimeOffset Utc, double MonotonicSeconds) reference;

            try
            {
                reference = await _ntpTimeReader.GetOnlineUtcAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                if (request == _refreshRequest)
                    SetTimeStatus(OnlineTimeStatus.Unconfirmed);
                operation.Complete("Cancelled");
                throw;
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.WARN, exception, new Dictionary<string, object>
                {
                    ["Reason"] = exception.Message
                });
                if (request == _refreshRequest)
                    SetTimeStatus(OnlineTimeStatus.Unconfirmed);
                return false;
            }

            if (request != _refreshRequest)
            {
                operation.Complete("Superseded", LogLevelType.DEBUG);
                return false;
            }

            _onlineTimeReference = reference;
            operation.Complete(attributes: new Dictionary<string, object>
            {
                ["Utc"] = reference.Utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture)
            });
            SetTimeStatus(OnlineTimeStatus.Confirmed);
            return true;
        }

        public long GetCurrentLogicalUtcSeconds()
        {
            var (utc, receivedAt) = _onlineTimeReference
                ?? throw new InvalidOperationException("Online time has not been confirmed.");
            return utc.AddSeconds(_ntpTimeReader.GetMonotonicSeconds() - receivedAt).ToUnixTimeSeconds();
        }

        public bool SaveLogicalUtc()
        {
            if (!IsLogicalUtcAvailable)
                return false;

            var utcSeconds = GetCurrentLogicalUtcSeconds();
            _dataGatewayService.SaveLogicalUtc(utcSeconds, utcSeconds);
            return true;
        }

        internal void ResetOnlineTime()
        {
            _refreshRequest++;
            _onlineTimeReference = null;
            SetTimeStatus(OnlineTimeStatus.Unconfirmed);
        }

        void SetTimeStatus(OnlineTimeStatus status)
        {
            if (TimeStatus == status)
                return;

            TimeStatus = status;
            OnlineTimeStatusChanged?.Invoke(status);
        }
    }
}
