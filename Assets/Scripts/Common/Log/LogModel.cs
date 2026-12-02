using System;
using Mono.Data.Sqlite;

namespace Scripts.Common.Log
{
    public class LogModel
    {
        internal readonly object SyncRoot = new();
        internal SqliteConnection Connection;
        internal DateTime CleanupDate;
        internal bool IsInitialized;
        internal bool IsClosed;

        public string DirectoryPath { get; set; }
        public string FilePath { get; set; }
        public string Session { get; internal set; }
        public string DeviceId { get; internal set; }
        public string DeviceName { get; internal set; }
        public string Platform { get; internal set; }
        public string Version { get; internal set; }
    }
}
