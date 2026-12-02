using System;
using UnityEngine;

namespace Scripts.Common.Log
{
    public static class LogStartupContext
    {
        static DateTime _startupTime = DateTime.Now;

        public static string Session { get; private set; } = Guid.NewGuid().ToString("N");
        public static string StartupTimestamp => _startupTime.ToString("yyMMddHHmmss");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void CaptureStartup()
        {
            _startupTime = DateTime.Now;
            Session = Guid.NewGuid().ToString("N");
        }
    }
}
