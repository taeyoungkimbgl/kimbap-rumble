using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Data.Sqlite;
using Scripts.Common.Log;
using VContainer;

namespace Scripts.Features.DataGateway.Modules.Reader
{
    public sealed class DataGatewayReader
    {
        [Inject] ILogService _log;
        [Inject] DataGatewayModel _model;
        [Inject] DataGatewaySqlReader _sqlReader;

        public List<Dictionary<string, object>> ReadMaster(
            string fileName,
            string sqlId,
            IReadOnlyDictionary<string, object> parameters = null)
        {
            return Read(_model.MasterConnection, fileName, sqlId, parameters);
        }

        public List<Dictionary<string, object>> ReadSave(
            string fileName,
            string sqlId,
            IReadOnlyDictionary<string, object> parameters = null,
            SqliteTransaction transaction = null)
        {
            return Read(_model.SaveConnection, fileName, sqlId, parameters, transaction);
        }

        public long ReadSaveScalarLong(
            string fileName,
            string sqlId,
            SqliteTransaction transaction,
            IReadOnlyDictionary<string, object> parameters = null)
        {
            using var command = _model.SaveConnection.CreateCommand();
            command.CommandText = _sqlReader.ReadXml(fileName, "select", sqlId);
            command.Transaction = transaction;
            Bind(command, parameters);
            return (long)command.ExecuteScalar();
        }

        public void ValidateMasterStructure()
        {
            RequireMasterTable("master_metadata",
                ("pack_id", "TEXT"), ("schema_version", "INTEGER"), ("content_version", "INTEGER"));
            RequireMasterTable("equipment",
                ("equipment_id", "TEXT"), ("slot_type", "TEXT"), ("name_key", "TEXT"),
                ("home_image_path", "TEXT"), ("photo_image_path", "TEXT"),
                ("list_icon_image_path", "TEXT"), ("detail_icon_image_path", "TEXT"),
                ("is_initial_owned", "INTEGER"), ("sort_order", "INTEGER"));
            RequireMasterTable("locations",
                ("location_id", "TEXT"), ("internal_name", "TEXT"), ("sort_order", "INTEGER"));
            RequireMasterTable("photo_variants",
                ("photo_variant_id", "TEXT"), ("location_id", "TEXT"), ("fragment_index", "INTEGER"),
                ("background_image_path", "TEXT"), ("character_image_path", "TEXT"), ("sort_order", "INTEGER"));
            RequireMasterTable("photo_layer_layouts",
                ("photo_layer_layout_id", "TEXT"), ("photo_variant_id", "TEXT"), ("layer_type", "TEXT"),
                ("position_x", "REAL"), ("position_y", "REAL"), ("rotation_degrees", "REAL"),
                ("scale_x", "REAL"), ("scale_y", "REAL"), ("sorting_order", "INTEGER"));
            RequireMasterTable("photo_default_equipment",
                ("slot_type", "TEXT"), ("equipment_id", "TEXT"));
            RequireMasterTable("equipment_speed",
                ("equipment_id", "TEXT"), ("reduction_ratio", "REAL"));

            RequireMasterUnique("photo_variants", "location_id", "fragment_index");
            RequireMasterUnique("photo_layer_layouts", "photo_variant_id", "layer_type");
            RequireMasterReference("photo_variants", "location_id", "locations", "location_id");
            RequireMasterReference("photo_layer_layouts", "photo_variant_id", "photo_variants", "photo_variant_id");
            RequireMasterReference("photo_default_equipment", "equipment_id", "equipment", "equipment_id");
            RequireMasterReference("equipment_speed", "equipment_id", "equipment", "equipment_id");
        }

        void RequireMasterTable(string tableName, params (string Name, string Type)[] columns)
        {
            var rows = ReadMasterStructure("table_columns", tableName);
            foreach (var column in columns)
            {
                var row = rows.SingleOrDefault(value => Convert.ToString(value["name"]) == column.Name);
                if (row == null ||
                    !string.Equals(Convert.ToString(row["type"]), column.Type, StringComparison.OrdinalIgnoreCase) ||
                    Convert.ToInt32(row["notnull"]) != 1 ||
                    Convert.ToInt32(row["pk"]) != (column.Name == columns[0].Name ? 1 : 0))
                {
                    throw new InvalidDataException($"Invalid master column contract: {tableName}.{column.Name}");
                }
            }
            if (rows.Count(value => Convert.ToInt32(value["pk"]) != 0) != 1)
            {
                throw new InvalidDataException($"Invalid master primary key: {tableName}");
            }
        }

        void RequireMasterUnique(string tableName, params string[] columns)
        {
            var indexes = ReadMasterStructure("unique_index_columns", tableName)
                .GroupBy(row => Convert.ToString(row["index_name"]));
            if (!indexes.Any(index => index.Select(row => Convert.ToString(row["column_name"])).SequenceEqual(columns)))
            {
                throw new InvalidDataException($"Missing master unique constraint: {tableName}({string.Join(", ", columns)})");
            }
        }

        void RequireMasterReference(string tableName, string columnName, string targetTable, string targetColumn)
        {
            var rows = ReadMasterStructure("table_references", tableName);
            if (!rows.Any(row => Convert.ToString(row["source_column"]) == columnName &&
                                 Convert.ToString(row["target_table"]) == targetTable &&
                                 Convert.ToString(row["target_column"]) == targetColumn))
            {
                throw new InvalidDataException($"Missing master foreign key: {tableName}.{columnName}");
            }
        }

        List<Dictionary<string, object>> ReadMasterStructure(string sqlId, string tableName)
        {
            var parameters = new Dictionary<string, object> { ["@table_name"] = tableName };
            return ReadMaster("connection_sql.xml", sqlId, parameters);
        }

        static void Bind(SqliteCommand command, IReadOnlyDictionary<string, object> parameters)
        {
            if (parameters == null)
            {
                return;
            }

            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter.Key, parameter.Value ?? System.DBNull.Value);
            }
        }

        List<Dictionary<string, object>> Read(
            SqliteConnection connection,
            string fileName,
            string sqlId,
            IReadOnlyDictionary<string, object> parameters,
            SqliteTransaction transaction = null)
        {
            using var command = connection.CreateCommand();
            command.CommandText = _sqlReader.ReadXml(fileName, "select", sqlId);
            command.Transaction = transaction;
            Bind(command, parameters);

            var rows = new List<Dictionary<string, object>>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var row = new Dictionary<string, object>(reader.FieldCount);
                for (var index = 0; index < reader.FieldCount; index++)
                {
                    row.Add(reader.GetName(index), reader.GetValue(index));
                }
                rows.Add(row);
            }
            _log.Write(new LogEntryData
            {
                Level = LogLevelType.DEBUG,
                Category = "Data",
                Source = "DataGatewayReader.Read",
                Event = "QueryCompleted",
                Result = "Succeeded",
                Attributes = new Dictionary<string, object>
                {
                    ["DatabasePath"] = connection == _model.MasterConnection
                        ? _model.MasterDatabasePath : _model.SaveDatabasePath,
                    ["Catalog"] = fileName,
                    ["SqlId"] = sqlId,
                    ["RowCount"] = rows.Count
                }
            });
            return rows;
        }
    }
}
