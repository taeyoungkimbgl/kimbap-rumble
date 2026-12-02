using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Scripts.Common.Log
{
    public sealed class LogOperationContext
    {
        readonly ILogService _log;
        readonly string _category;
        readonly string _source;
        readonly string _operation;
        readonly string _scene;
        readonly Dictionary<string, object> _attributes;
        readonly long _startedAt;

        public string OperationId { get; } = Guid.NewGuid().ToString("N");

        internal LogOperationContext(ILogService log, string category, string source,
            string operation, string scene, Dictionary<string, object> attributes)
        {
            _log = log;
            _category = category;
            _source = source;
            _operation = operation;
            _scene = scene;
            _attributes = attributes == null
                ? new Dictionary<string, object>()
                : new Dictionary<string, object>(attributes);
            _startedAt = Stopwatch.GetTimestamp();

            _log.Write(CreateEntry(LogLevelType.DEBUG, "Started"));
        }

        public void Complete(string result = "Succeeded", LogLevelType level = LogLevelType.INFO,
            Exception exception = null, Dictionary<string, object> attributes = null)
        {
            var entry = CreateEntry(level, "Completed");
            entry.Result = result;
            entry.DurationMs = (Stopwatch.GetTimestamp() - _startedAt) * 1000d / Stopwatch.Frequency;
            entry.Exception = exception?.ToString();
            if (attributes != null)
            {
                foreach (var attribute in attributes)
                    entry.Attributes[attribute.Key] = attribute.Value;
            }
            _log.Write(entry);
        }

        LogEntryData CreateEntry(LogLevelType level, string phase)
        {
            return new LogEntryData
            {
                Level = level,
                Category = _category,
                Source = _source,
                Event = _operation + phase,
                OperationId = OperationId,
                Scene = _scene,
                Attributes = new Dictionary<string, object>(_attributes)
            };
        }
    }
}
