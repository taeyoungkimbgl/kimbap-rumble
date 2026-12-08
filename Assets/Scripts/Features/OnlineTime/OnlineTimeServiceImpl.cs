using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Scripts.Common.Log;
using Scripts.Features.DataGateway;
using Scripts.Features.OnlineTime.Modules;
using VContainer;

namespace Scripts.Features.OnlineTime
{
    internal sealed class OnlineTimeServiceImpl : IOnlineTimeService
    {
        [Inject] OnlineTimeModel _model;
        [Inject] NtpTimeReader _ntpTimeReader;
        [Inject] IDataGatewayService _dataGateway;
        [Inject] ILogService _log;
        [Inject] CancellationTokenSource _scopeLifetime;

        public event Action<OnlineTimeStatus> OnlineTimeStatusChanged;

        public OnlineTimeStatus TimeStatus => _model.TimeStatus;
        public bool IsLogicalUtcAvailable => TimeStatus == OnlineTimeStatus.Confirmed;

        public async Task<bool> RefreshOnlineUtcAsync(CancellationToken cancellationToken)
        {
            using var requestLifetime = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken, _scopeLifetime.Token);
            var token = requestLifetime.Token;
            token.ThrowIfCancellationRequested();

            var request = ++_model.RefreshRequest;
            _model.Reference = null;
            SetTimeStatus(OnlineTimeStatus.Checking);

            var operation = _log.BeginOperation("Clock",
                nameof(OnlineTimeServiceImpl) + "." + nameof(RefreshOnlineUtcAsync), "OnlineTime");
            (DateTimeOffset Utc, double MonotonicSeconds) reference;

            try
            {
                token.ThrowIfCancellationRequested();
                reference = await _ntpTimeReader.GetOnlineUtcAsync(token);
                token.ThrowIfCancellationRequested();
            }
            catch (Exception exception)
            {
                if (token.IsCancellationRequested)
                {
                    if (request == _model.RefreshRequest)
                        SetTimeStatus(OnlineTimeStatus.Unconfirmed);
                    operation.Complete("Cancelled");
                    token.ThrowIfCancellationRequested();
                }

                if (request != _model.RefreshRequest)
                {
                    operation.Complete("Superseded", LogLevelType.DEBUG);
                    return false;
                }

                _model.HasUnresolvedRefreshFailure = true;
                operation.Complete("Failed", LogLevelType.WARN, exception, new Dictionary<string, object>
                {
                    ["Reason"] = exception.Message
                });
                SetTimeStatus(OnlineTimeStatus.Unconfirmed);
                return false;
            }

            if (request != _model.RefreshRequest)
            {
                operation.Complete("Superseded", LogLevelType.DEBUG);
                return false;
            }

            _model.Reference = reference;
            var result = _model.HasUnresolvedRefreshFailure ? "Recovered" : "Succeeded";
            _model.HasUnresolvedRefreshFailure = false;
            operation.Complete(result, attributes: new Dictionary<string, object>
            {
                ["Utc"] = reference.Utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture)
            });
            SetTimeStatus(OnlineTimeStatus.Confirmed);
            return true;
        }

        public long GetCurrentLogicalUtcSeconds()
        {
            var (utc, receivedAt) = _model.Reference
                ?? throw new InvalidOperationException("Online time has not been confirmed.");
            return utc.AddSeconds(_ntpTimeReader.GetMonotonicSeconds() - receivedAt).ToUnixTimeSeconds();
        }

        public bool SaveLogicalUtc()
        {
            if (!IsLogicalUtcAvailable)
                return false;

            var utcSeconds = GetCurrentLogicalUtcSeconds();
            _dataGateway.SaveLogicalUtc(utcSeconds, utcSeconds);
            return true;
        }

        public void ResetOnlineTime()
        {
            _model.RefreshRequest++;
            _model.Reference = null;
            SetTimeStatus(OnlineTimeStatus.Unconfirmed);
        }

        void SetTimeStatus(OnlineTimeStatus status)
        {
            if (_model.TimeStatus == status)
                return;

            _model.TimeStatus = status;
            if (!_scopeLifetime.IsCancellationRequested)
                OnlineTimeStatusChanged?.Invoke(status);
        }
    }
}
