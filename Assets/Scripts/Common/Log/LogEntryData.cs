using System;
using System.Collections.Generic;

namespace Scripts.Common.Log
{
    public sealed class LogEntryData
    {
        public DateTime Timestamp { get; set; }
        public LogLevelType Level { get; set; }
        public string Category { get; set; }
        public string Source { get; set; }
        public string Event { get; set; }
        public string Session { get; set; }
        public string OperationId { get; set; }
        public string Result { get; set; }
        public double? DurationMs { get; set; }
        public string Scene { get; set; }
        public Dictionary<string, object> Attributes { get; set; }
        public string Detail { get; set; }
        public string Exception { get; set; }
    }
}
