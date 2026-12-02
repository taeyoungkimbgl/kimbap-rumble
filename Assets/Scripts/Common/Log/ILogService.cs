using System;
using System.Collections.Generic;

namespace Scripts.Common.Log
{
    public interface ILogService
    {
        void Initialize(string session);
        void Write(string content);
        void Write(LogLevelType level, string category, string source, string eventName,
            string detail = null, Exception exception = null);
        void Write(LogEntryData entry);
        LogOperationContext BeginOperation(string category, string source, string operation,
            string scene = null, Dictionary<string, object> attributes = null);
        void Close();
    }
}
