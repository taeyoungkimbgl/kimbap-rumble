using System;

namespace Scripts.Common.Log
{
    [Serializable]
    public sealed class LogConfig
    {
        public LogLevelType MinimumLevel = LogLevelType.INFO;
    }
}
