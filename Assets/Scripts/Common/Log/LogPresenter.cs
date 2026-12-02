using System;
using UnityEngine;
using VContainer;

namespace Scripts.Common.Log
{
    public sealed class LogPresenter : IDisposable
    {
        [Inject] ILogService _log;

        bool _subscribed;

        public void Initialize()
        {
            if (_subscribed)
                return;

            _log.Initialize(LogStartupContext.Session);
            Application.logMessageReceivedThreaded += OnUnityLog;
            _subscribed = true;
        }

        public void Dispose()
        {
            if (!_subscribed)
                return;

            Application.logMessageReceivedThreaded -= OnUnityLog;
            _subscribed = false;
            _log.Close();
        }

        void OnUnityLog(string message, string stackTrace, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert)
                return;

            _log.Write(new LogEntryData
            {
                Level = LogLevelType.ERROR,
                Category = "Unity",
                Source = "error",
                Event = "Received",
                Detail = message,
                Exception = stackTrace
            });
        }
    }
}
