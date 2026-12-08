using System;
using System.Data;
using System.IO;
using Mono.Data.Sqlite;

namespace Scripts.Features.DataGateway
{
    public sealed class DataGatewayModel : IDisposable
    {
        public const int SupportedMasterSchemaVersion = 2;
        public const int SupportedSaveSchemaVersion = 3;
        public const string SupportedClockSource = "google_ntp_v1";

        public string BaseContentPath { get; private set; }
        public string MasterDatabasePath { get; private set; }
        public string SqlCatalogPath { get; private set; }
        public string SaveDatabasePath { get; private set; }
        public SqliteConnection MasterConnection { get; private set; }
        public SqliteConnection SaveConnection { get; private set; }
        public bool IsInitialized { get; private set; }

        internal void SetMasterPaths(string streamingAssetsPath)
        {
            BaseContentPath = Path.Combine(streamingAssetsPath, "Base");
            MasterDatabasePath = Path.Combine(streamingAssetsPath, "database", "master.db");
            SqlCatalogPath = Path.Combine(streamingAssetsPath, "database", "sql");
        }

        internal void SetSavePath(string persistentDataPath)
        {
            SaveDatabasePath = Path.Combine(persistentDataPath, "database", "save.db");
        }

        public void OpenMasterConnection()
        {
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = MasterDatabasePath,
                ReadOnly = true
            };
            MasterConnection = new SqliteConnection(builder.ToString());
            MasterConnection.Open();
        }

        public void OpenSaveConnection(string path, bool readOnly, bool failIfMissing)
        {
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = path,
                ReadOnly = readOnly,
                FailIfMissing = failIfMissing
            };
            SaveConnection = new SqliteConnection(builder.ToString());
            SaveConnection.Open();
        }

        public void CloseSaveConnection()
        {
            IsInitialized = false;
            var connection = SaveConnection;
            SaveConnection = null;
            connection?.Dispose();
        }

        public void CloseMasterConnection()
        {
            IsInitialized = false;
            var connection = MasterConnection;
            MasterConnection = null;
            connection?.Dispose();
        }

        public void CompleteInitialization()
        {
            if (MasterConnection == null || MasterConnection.State != ConnectionState.Open ||
                SaveConnection == null || SaveConnection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException("DataGateway has not been initialized.");
            }
            IsInitialized = true;
        }

        public void EnsureInitialized()
        {
            if (!IsInitialized)
            {
                throw new InvalidOperationException("DataGateway has not been initialized.");
            }
        }

        public void Dispose()
        {
            try
            {
                CloseSaveConnection();
            }
            finally
            {
                CloseMasterConnection();
            }
        }
    }
}
