using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Mono.Data.Sqlite;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;
using VContainer;

namespace Scripts.Common.Log
{
    public class LogServiceImpl : ILogService, IDisposable
    {
        const string FallbackDeviceIdKey = "Common.Log.FallbackDeviceId";
        const string SchemaSql = @"
            CREATE TABLE IF NOT EXISTS logging_event (
                timestmp BIGINT NOT NULL, formatted_message TEXT NOT NULL,
                logger_name VARCHAR(254) NOT NULL, level_string VARCHAR(254) NOT NULL,
                thread_name VARCHAR(254), reference_flag SMALLINT,
                arg0 VARCHAR(254), arg1 VARCHAR(254), arg2 VARCHAR(254), arg3 VARCHAR(254),
                caller_filename VARCHAR(254), caller_class VARCHAR(254),
                caller_method VARCHAR(254), caller_line CHAR(4),
                event_id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT);
            CREATE TABLE IF NOT EXISTS logging_event_property (
                event_id BIGINT NOT NULL, mapped_key VARCHAR(254) NOT NULL,
                mapped_value VARCHAR(254) NOT NULL, PRIMARY KEY (event_id, mapped_key),
                FOREIGN KEY (event_id) REFERENCES logging_event(event_id));
            CREATE TABLE IF NOT EXISTS logging_event_exception (
                event_id BIGINT NOT NULL, i SMALLINT NOT NULL, trace_line VARCHAR(254) NOT NULL,
                PRIMARY KEY (event_id, i),
                FOREIGN KEY (event_id) REFERENCES logging_event(event_id));
            CREATE INDEX IF NOT EXISTS logging_event_timestmp ON logging_event(timestmp);";
        static readonly UTF8Encoding Encoding = new(false);
        static readonly Regex LogFileName = new(
            @"^(?<date>\d{8})-.+\.log$|^diagnostic-(?<date>\d{8})\.log$",
            RegexOptions.CultureInvariant);
        static readonly JsonSerializerSettings JsonSettings = new()
        {
            Converters = { new StringEnumConverter() },
            Culture = CultureInfo.InvariantCulture
        };

        [Inject] LogModel _model;
        [Inject] LogConfig _config;

        public void Initialize(string session)
        {
            lock (_model.SyncRoot)
            {
                if (_model.IsInitialized || _model.IsClosed)
                    return;

                _model.Session = session;
                var now = DateTime.Now;
                try
                {
                    _model.DirectoryPath = Path.Combine(Application.persistentDataPath, "Logs");
                    _model.FilePath = Path.Combine(Application.persistentDataPath, "database", "logback.db");
                    _model.DeviceId = GetDeviceId();
                    _model.DeviceName = SystemInfo.deviceName;
                    _model.Platform = Application.platform.ToString();
                    _model.Version = Application.version;
                    Directory.CreateDirectory(_model.DirectoryPath);
                    Directory.CreateDirectory(Path.GetDirectoryName(_model.FilePath));
                    _model.Connection = new SqliteConnection(new SqliteConnectionStringBuilder
                    {
                        DataSource = _model.FilePath,
                        Version = 3
                    }.ConnectionString);
                    _model.Connection.Open();
                    using (var command = _model.Connection.CreateCommand())
                    {
                        command.CommandText = "PRAGMA foreign_keys = ON;";
                        command.ExecuteNonQuery();
                        command.CommandText = SchemaSql;
                        command.ExecuteNonQuery();
                    }
                    DeleteExpiredLogs(now);
                    SaveEntry(new LogEntryData
                    {
                        Level = LogLevelType.INFO,
                        Category = "App",
                        Source = "LogServiceImpl.Initialize",
                        Event = "SessionStarted",
                        Detail = $"Session={_model.Session} Device-id={_model.DeviceId} " +
                                 $"Device={_model.DeviceName} Platform={_model.Platform} App={_model.Version}"
                    }, now);
                    Application.logMessageReceivedThreaded += OnUnityLog;
                    _model.IsInitialized = true;
                }
                catch (Exception exception)
                {
                    WriteDiagnostic("Prepare", exception, now);
                    CloseConnection(now);
                }
            }
        }

        public void Write(string content)
        {
            Write(LogLevelType.INFO, "App", "general", "Message", content);
        }

        public void Write(LogLevelType level, string category, string source, string eventName,
            string detail = null, Exception exception = null)
        {
            Write(new LogEntryData
            {
                Level = level,
                Category = category,
                Source = source,
                Event = eventName,
                Detail = detail,
                Exception = exception?.ToString()
            });
        }

        public void Write(LogEntryData entry)
        {
            lock (_model.SyncRoot)
            {
                // A queued Unity callback can outlive unsubscription during shutdown.
                if (!_model.IsInitialized || _model.IsClosed || (int)entry.Level < (int)_config.MinimumLevel)
                    return;

                var now = DateTime.Now;
                try
                {
                    DeleteExpiredLogs(now);
                    SaveEntry(entry, now);
                }
                catch (Exception exception)
                {
                    WriteDiagnostic("Write", exception, now);
                }
            }
        }

        public LogOperationContext BeginOperation(string category, string source, string operation,
            string scene = null, Dictionary<string, object> attributes = null)
        {
            return new LogOperationContext(this, category, source, operation, scene, attributes);
        }

        public void Close()
        {
            lock (_model.SyncRoot)
            {
                if (_model.IsClosed)
                    return;

                if (_model.IsInitialized)
                    Application.logMessageReceivedThreaded -= OnUnityLog;

                Write(LogLevelType.INFO, "App", "LogServiceImpl.Close", "SessionEnded");
                _model.IsClosed = true;
                CloseConnection(DateTime.Now);
            }
        }

        void IDisposable.Dispose() => Close();

        void OnUnityLog(string message, string stackTrace, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert)
                return;

            Write(new LogEntryData
            {
                Level = LogLevelType.ERROR,
                Category = "Unity",
                Source = "error",
                Event = "Received",
                Detail = message,
                Exception = stackTrace
            });
        }

        void SaveEntry(LogEntryData entry, DateTime now)
        {
            entry.Timestamp = now;
            entry.Session = _model.Session;
            var detail = _config.MinimumLevel == LogLevelType.DEBUG
                ? JsonConvert.SerializeObject(entry, Formatting.None, JsonSettings)
                : FormatDetail(entry);
            var properties = CreateProperties(entry);
            var traceLines = string.IsNullOrEmpty(entry.Exception)
                ? Array.Empty<string>()
                : entry.Exception.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

            using var transaction = _model.Connection.BeginTransaction();
            using var command = _model.Connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"INSERT INTO logging_event
                (timestmp, formatted_message, logger_name, level_string, thread_name, reference_flag)
                VALUES (@time, @message, @logger, @level, @thread, @references);";
            command.Parameters.AddWithValue("@time", new DateTimeOffset(now).ToUnixTimeMilliseconds());
            command.Parameters.AddWithValue("@message", FormatMessage(entry.Level,
                entry.Category, entry.Source, entry.Event, detail));
            command.Parameters.AddWithValue("@logger", entry.Source);
            command.Parameters.AddWithValue("@level", entry.Level.ToString());
            command.Parameters.AddWithValue("@thread", (object)Thread.CurrentThread.Name ?? DBNull.Value);
            command.Parameters.AddWithValue("@references", (properties.Count > 0 ? 1 : 0) |
                (traceLines.Length > 0 ? 2 : 0));
            command.ExecuteNonQuery();
            command.Parameters.Clear();
            command.CommandText = "SELECT last_insert_rowid();";
            var eventId = (long)command.ExecuteScalar();

            command.CommandText = @"INSERT INTO logging_event_property
                (event_id, mapped_key, mapped_value) VALUES (@id, @key, @value);";
            command.Parameters.AddWithValue("@id", eventId);
            command.Parameters.AddWithValue("@key", "");
            command.Parameters.AddWithValue("@value", "");
            foreach (var property in properties)
            {
                command.Parameters["@key"].Value = property.Key;
                command.Parameters["@value"].Value = property.Value;
                command.ExecuteNonQuery();
            }

            command.Parameters.Clear();
            command.CommandText = @"INSERT INTO logging_event_exception
                (event_id, i, trace_line) VALUES (@id, @line, @trace);";
            command.Parameters.AddWithValue("@id", eventId);
            command.Parameters.AddWithValue("@line", 0);
            command.Parameters.AddWithValue("@trace", "");
            for (var i = 0; i < traceLines.Length; i++)
            {
                command.Parameters["@line"].Value = i;
                command.Parameters["@trace"].Value = traceLines[i];
                command.ExecuteNonQuery();
            }
            transaction.Commit();
        }

        static Dictionary<string, string> CreateProperties(LogEntryData entry)
        {
            var properties = new Dictionary<string, string>
            {
                ["Session"] = entry.Session,
                ["Category"] = entry.Category,
                ["Event"] = entry.Event
            };
            if (!string.IsNullOrEmpty(entry.OperationId))
                properties.Add("OperationId", entry.OperationId);
            if (!string.IsNullOrEmpty(entry.Result))
                properties.Add("Result", entry.Result);
            if (entry.DurationMs.HasValue)
                properties.Add("DurationMs", entry.DurationMs.Value.ToString("R", CultureInfo.InvariantCulture));
            if (!string.IsNullOrEmpty(entry.Scene))
                properties.Add("Scene", entry.Scene);
            if (!string.IsNullOrEmpty(entry.Detail))
                properties.Add("Detail", entry.Detail);
            if (entry.Attributes != null)
            {
                foreach (var attribute in entry.Attributes)
                    properties.Add("Attributes." + attribute.Key,
                        JsonConvert.SerializeObject(attribute.Value, Formatting.None, JsonSettings));
            }
            return properties;
        }

        static string GetDeviceId()
        {
            var deviceId = SystemInfo.deviceUniqueIdentifier;
            if (!string.IsNullOrEmpty(deviceId) && deviceId != SystemInfo.unsupportedIdentifier)
                return deviceId;

            deviceId = PlayerPrefs.GetString(FallbackDeviceIdKey, string.Empty);
            if (string.IsNullOrEmpty(deviceId))
            {
                deviceId = Guid.NewGuid().ToString("N");
                PlayerPrefs.SetString(FallbackDeviceIdKey, deviceId);
                PlayerPrefs.Save();
            }
            return deviceId;
        }

        void CloseConnection(DateTime now)
        {
            var connection = _model.Connection;
            _model.Connection = null;
            try
            {
                connection?.Dispose();
            }
            catch (Exception exception)
            {
                WriteDiagnostic("Close", exception, now);
            }
        }

        void DeleteExpiredLogs(DateTime now)
        {
            if (_model.CleanupDate == now.Date)
                return;

            _model.CleanupDate = now.Date;
            try
            {
                // Keep today and the preceding six local calendar days, as with the old files.
                var cutoff = new DateTimeOffset(now.Date.AddDays(-6)).ToUnixTimeMilliseconds();
                using var transaction = _model.Connection.BeginTransaction();
                using var command = _model.Connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = @"
                    DELETE FROM logging_event_property WHERE event_id IN
                        (SELECT event_id FROM logging_event WHERE timestmp < @cutoff);
                    DELETE FROM logging_event_exception WHERE event_id IN
                        (SELECT event_id FROM logging_event WHERE timestmp < @cutoff);
                    DELETE FROM logging_event WHERE timestmp < @cutoff;";
                command.Parameters.AddWithValue("@cutoff", cutoff);
                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception exception)
            {
                WriteDiagnostic("DeleteExpiredLog", exception, now);
            }

            try
            {
                foreach (var path in Directory.EnumerateFiles(_model.DirectoryPath, "*.log"))
                {
                    var match = LogFileName.Match(Path.GetFileName(path));
                    if (!match.Success || !DateTime.TryParseExact(match.Groups["date"].Value,
                            "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                        || date > now.Date.AddDays(-7))
                        continue;

                    try
                    {
                        File.Delete(path);
                    }
                    catch (Exception exception)
                    {
                        WriteDiagnostic("DeleteExpiredLog", exception, now);
                    }
                }
            }
            catch (Exception exception)
            {
                WriteDiagnostic("DeleteExpiredLog", exception, now);
            }
        }

        void WriteDiagnostic(string operation, Exception exception, DateTime now)
        {
            try
            {
                Directory.CreateDirectory(_model.DirectoryPath);
                var date = now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
                var path = Path.Combine(_model.DirectoryPath, $"diagnostic-{date}.log");
                using var writer = new StreamWriter(new FileStream(path, FileMode.Append,
                    FileAccess.Write, FileShare.ReadWrite), Encoding);
                writer.WriteLine(FormatLine(now, LogLevelType.ERROR, "Log",
                    "LogServiceImpl." + operation, "Failed", exception.ToString()));
                writer.Flush();
            }
            catch
            {
                // A failed diagnostic write must not recurse into Unity or normal logging.
            }
        }

        static string FormatLine(DateTime now, LogLevelType level, string category,
            string source, string eventName, string detail)
        {
            var time = now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
            return $"[{time}] " + FormatMessage(level, category, source, eventName, detail);
        }

        static string FormatMessage(LogLevelType level, string category,
            string source, string eventName, string detail)
        {
            var prefix = $"[{level.ToString().PadRight(5)}] [{category}][{source}]{eventName}";
            return string.IsNullOrEmpty(detail) ? prefix : prefix + ": " + Escape(detail);
        }

        static string FormatDetail(LogEntryData entry)
        {
            var values = new List<string>();
            if (!string.IsNullOrEmpty(entry.OperationId))
                values.Add("OperationId=" + entry.OperationId);
            if (!string.IsNullOrEmpty(entry.Result))
                values.Add("Result=" + entry.Result);
            if (entry.DurationMs.HasValue)
                values.Add("DurationMs=" + entry.DurationMs.Value.ToString("0.###", CultureInfo.InvariantCulture));
            if (!string.IsNullOrEmpty(entry.Scene))
                values.Add("Scene=" + entry.Scene);
            if (entry.Attributes != null)
            {
                foreach (var attribute in entry.Attributes)
                    values.Add(attribute.Key + "=" + Convert.ToString(attribute.Value, CultureInfo.InvariantCulture));
            }
            if (!string.IsNullOrEmpty(entry.Detail))
                values.Add(entry.Detail);
            if (!string.IsNullOrEmpty(entry.Exception))
                values.Add("Exception=" + entry.Exception);
            return string.Join(" ", values);
        }

        static string Escape(string value)
        {
            return value.Replace("\r", "\\r").Replace("\n", "\\n");
        }
    }
}
