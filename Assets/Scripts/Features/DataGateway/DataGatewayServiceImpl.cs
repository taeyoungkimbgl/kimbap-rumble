using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Data.Sqlite;
using Scripts.Common.Log;
using VContainer;
using Scripts.Features.DataGateway.Data;
using Scripts.Features.DataGateway.Modules.Reader;
using Scripts.Features.DataGateway.Modules.Writer;

namespace Scripts.Features.DataGateway
{
    public sealed class DataGatewayServiceImpl : IDataGatewayService
    {
        [Inject] ILogService _log;
        [Inject] DataGatewayModel _model;
        [Inject] DataGatewaySqlReader _sqlReader;
        [Inject] DataGatewayReader _reader;
        [Inject] MasterMetadataReader _masterMetadataReader;
        [Inject] EquipmentReader _equipmentReader;
        [Inject] LocationReader _locationReader;
        [Inject] PhotoVariantReader _photoVariantReader;
        [Inject] PhotoLayerLayoutReader _photoLayerLayoutReader;
        [Inject] PhotoDefaultEquipmentReader _photoDefaultEquipmentReader;
        [Inject] EquipmentSpeedReader _equipmentSpeedReader;
        [Inject] SaveMetadataReader _saveMetadataReader;
        [Inject] PlayerSettingsReader _playerSettingsReader;
        [Inject] OwnedEquipmentReader _ownedEquipmentReader;
        [Inject] EquippedItemReader _equippedItemReader;
        [Inject] ActiveRumbleReader _activeRumbleReader;
        [Inject] AlbumPhotoReader _albumPhotoReader;
        [Inject] DiscoveredLocationReader _discoveredLocationReader;
        [Inject] DataGatewaySaveWriter _saveWriter;

        public event Action EquippedItemsChanged;
        public event Action RumbleChanged;

        public bool IsInitialized => _model.IsInitialized;

        public void Initialize(string streamingAssetsPath, string persistentDataPath)
        {
            var operation = _log.BeginOperation("Data", "DataGatewayServiceImpl.Initialize",
                "Initialize", "SystemScene", new Dictionary<string, object>
                {
                    ["MasterDatabasePath"] = Path.Combine(streamingAssetsPath, "database", "master.db"),
                    ["SaveDatabasePath"] = Path.Combine(persistentDataPath, "database", "save.db")
                });
            var stage = "ClosePreviousConnections";
            try
            {
                CloseConnections("Reinitialize", operation.OperationId, stage);
                _model.SetMasterPaths(streamingAssetsPath);
                _model.SetSavePath(persistentDataPath);
                var masterMetadata = OpenAndValidateMaster(operation.OperationId, ref stage);

                stage = "PrepareSave";
                var createdSave = !File.Exists(_model.SaveDatabasePath) && TryCreateSave(masterMetadata);
                stage = "ValidateSave";
                OpenSaveConnection(_model.SaveDatabasePath, readOnly: true);
                var legacyRumble = _activeRumbleReader.UsesLegacySchema();
                var saveMetadata = ValidateSave(legacyRumble);
                _model.CloseSaveConnection();

                stage = "OpenSaveForWriting";
                OpenSaveConnection(_model.SaveDatabasePath, readOnly: false);
                if (legacyRumble)
                {
                    stage = "ValidateSave";
                    _saveWriter.UpgradeRumbleSchema(transaction => ValidateSave(transaction: transaction));
                }
                if (saveMetadata.BaseContentVersion != masterMetadata.ContentVersion)
                {
                    stage = "UpdateBaseContentVersion";
                    _saveWriter.SaveBaseContentVersion(masterMetadata.ContentVersion);
                }

                stage = "CompleteInitialization";
                _model.CompleteInitialization();
                operation.Complete(attributes: new Dictionary<string, object>
                {
                    ["PackId"] = masterMetadata.PackId,
                    ["MasterSchemaVersion"] = masterMetadata.SchemaVersion,
                    ["MasterVersion"] = masterMetadata.ContentVersion,
                    ["SaveVersion"] = DataGatewayModel.SupportedSaveSchemaVersion,
                    ["CreatedSave"] = createdSave,
                    ["SaveAction"] = createdSave ? "Created" : "Loaded",
                    ["MasterConnectionState"] = _model.MasterConnection.State.ToString(),
                    ["SaveConnectionState"] = _model.SaveConnection.State.ToString(),
                    ["IsInitialized"] = _model.IsInitialized
                });
            }
            catch (Exception exception)
            {
                var path = stage is "OpenMaster" or "ValidateMaster"
                    ? _model.MasterDatabasePath
                    : _model.SaveDatabasePath;
                throw CreateInitializationFailure(exception, operation.OperationId, stage, path);
            }
        }

        public MasterMetadataData ReadMasterMetadata() => ReadInitialized(_masterMetadataReader.Read);
        public IReadOnlyList<EquipmentData> ReadEquipment() => ReadInitialized(_equipmentReader.ReadAll);
        public EquipmentData ReadEquipment(string equipmentId) => ReadInitialized(() => _equipmentReader.ReadById(equipmentId));
        public IReadOnlyList<LocationData> ReadLocations() => ReadInitialized(_locationReader.ReadAll);
        public LocationData ReadLocation(string locationId) => ReadInitialized(() => _locationReader.ReadById(locationId));
        public IReadOnlyList<PhotoVariantData> ReadPhotoVariants() => ReadInitialized(_photoVariantReader.ReadAll);
        public IReadOnlyList<PhotoVariantData> ReadPhotoVariants(string locationId) => ReadInitialized(() => _photoVariantReader.ReadByLocationId(locationId));
        public IReadOnlyList<PhotoLayerLayoutData> ReadPhotoLayerLayouts() => ReadInitialized(_photoLayerLayoutReader.ReadAll);
        public IReadOnlyList<PhotoLayerLayoutData> ReadPhotoLayerLayouts(string photoVariantId) => ReadInitialized(() => _photoLayerLayoutReader.ReadByPhotoVariantId(photoVariantId));
        public IReadOnlyList<PhotoDefaultEquipmentData> ReadPhotoDefaultEquipment() => ReadInitialized(_photoDefaultEquipmentReader.ReadAll);
        public IReadOnlyList<EquipmentSpeedData> ReadEquipmentSpeed() => ReadInitialized(_equipmentSpeedReader.ReadAll);
        public SaveMetadataData ReadSaveMetadata() => _saveMetadataReader.Read();
        public PlayerSettingsData ReadPlayerSettings() => ReadInitialized(_playerSettingsReader.Read);
        public IReadOnlyList<OwnedEquipmentData> ReadOwnedEquipment() => _ownedEquipmentReader.ReadAll();
        public IReadOnlyList<EquippedItemData> ReadEquippedItems() => _equippedItemReader.ReadAll();
        public ActiveRumbleData ReadActiveRumble()
        {
            var rumble = _activeRumbleReader.Read();
            _log.Write(LogLevelType.DEBUG, "Rumble", "DataGatewayServiceImpl.ReadActiveRumble",
                "Read", "HasActiveRumble=" + (rumble != null));
            return rumble;
        }
        public IReadOnlyList<AlbumPhotoData> ReadAlbumPhotos() => _albumPhotoReader.ReadAll();
        public IReadOnlyList<DiscoveredLocationData> ReadDiscoveredLocations() => _discoveredLocationReader.ReadAll();
        public void SaveEquippedItem(EquippedItemData item, long? logicalUtcSeconds)
        {
            var operation = _log.BeginOperation("Equipment", "DataGatewayServiceImpl.SaveEquippedItem",
                "Save", attributes: new Dictionary<string, object>
                {
                    ["DatabasePath"] = _model.SaveDatabasePath,
                    ["Slot"] = item.SlotType,
                    ["EquipmentId"] = item.EquipmentId
                });
            bool changed;
            try
            {
                changed = _saveWriter.SaveEquippedItem(item, logicalUtcSeconds);
                operation.Complete(attributes: new Dictionary<string, object> { ["Transaction"] = "Committed" });
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
                throw;
            }

            if (changed)
                EquippedItemsChanged?.Invoke();
        }

        public void SaveActiveRumble(ActiveRumbleData rumble, long logicalUtcSeconds)
        {
            var operation = _log.BeginOperation("Rumble", "DataGatewayServiceImpl.SaveActiveRumble",
                "Save", attributes: new Dictionary<string, object>
                {
                    ["DatabasePath"] = _model.SaveDatabasePath,
                    ["RumbleId"] = rumble.RumbleId.ToString("D"),
                    ["StartedUtcSeconds"] = rumble.StartedUtcSeconds,
                    ["CompletesUtcSeconds"] = rumble.CompletesUtcSeconds,
                    ["WeaponId"] = rumble.WeaponId,
                    ["ShieldId"] = rumble.ShieldId,
                    ["AccessoryId"] = rumble.AccessoryId,
                    ["LocationId"] = rumble.LocationId,
                    ["PhotoVariantId"] = rumble.PhotoVariantId,
                    ["RewardCount"] = rumble.RewardEquipmentIds.Count
                });
            try
            {
                _saveWriter.SaveActiveRumble(rumble, logicalUtcSeconds);
                operation.Complete(attributes: new Dictionary<string, object> { ["Transaction"] = "Committed" });
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
                throw;
            }

            RumbleChanged?.Invoke();
        }

        public bool ShortenRumbleCompletion(Guid rumbleId, long completesUtcSeconds)
        {
            var operation = _log.BeginOperation("Rumble", "DataGatewayServiceImpl.ShortenRumbleCompletion",
                "ShortenCompletion", attributes: new Dictionary<string, object>
                {
                    ["DatabasePath"] = _model.SaveDatabasePath,
                    ["RumbleId"] = rumbleId.ToString("D"),
                    ["CompletesUtcSeconds"] = completesUtcSeconds
                });
            bool changed;
            try
            {
                changed = _saveWriter.ShortenRumbleCompletion(rumbleId, completesUtcSeconds);
                operation.Complete(changed ? "Succeeded" : "Unchanged",
                    attributes: new Dictionary<string, object> { ["Transaction"] = "Committed" });
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
                throw;
            }

            if (changed)
                RumbleChanged?.Invoke();

            return changed;
        }

        public ActiveRumbleData SaveRumbleResult(RumbleResultSaveData result)
        {
            var operation = _log.BeginOperation("Rewards", "DataGatewayServiceImpl.SaveRumbleResult",
                "Save", attributes: new Dictionary<string, object>
                {
                    ["DatabasePath"] = _model.SaveDatabasePath,
                    ["RumbleId"] = result.RumbleId.ToString("D")
                });
            ActiveRumbleData received;
            bool changed;
            try
            {
                (received, changed) = _saveWriter.SaveRumbleResult(result);
                operation.Complete(attributes: new Dictionary<string, object>
                {
                    ["PhotoId"] = received.AlbumPhotoId.Value,
                    ["PhotoVariantId"] = received.PhotoVariantId,
                    ["RewardCount"] = received.RewardEquipmentIds.Count,
                    ["Transaction"] = "Committed"
                });
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
                throw;
            }

            if (changed)
                RumbleChanged?.Invoke();

            return received;
        }

        public void SaveMute(bool mute)
        {
            _saveWriter.SaveMute(mute);
            _log.Write(new LogEntryData
            {
                Level = LogLevelType.INFO,
                Category = "Settings",
                Source = nameof(DataGatewayServiceImpl) + "." + nameof(SaveMute),
                Event = "MuteSaved",
                Result = "Succeeded",
                Attributes = new Dictionary<string, object>
                {
                    ["DatabasePath"] = _model.SaveDatabasePath,
                    ["Mute"] = mute,
                    ["Transaction"] = "Committed"
                }
            });
        }

        public void SaveLogicalUtc(long logicalUtcSeconds, long updatedUtcSeconds)
        {
            var operation = _log.BeginOperation("Clock", "DataGatewayServiceImpl.SaveLogicalUtc",
                "Save", attributes: new Dictionary<string, object>
                {
                    ["DatabasePath"] = _model.SaveDatabasePath,
                    ["LogicalUtcSeconds"] = logicalUtcSeconds
                });
            _saveWriter.SaveLogicalUtc(logicalUtcSeconds, updatedUtcSeconds);
            operation.Complete(level: LogLevelType.DEBUG,
                attributes: new Dictionary<string, object> { ["Transaction"] = "Committed" });
        }

        public byte[] ReadImageBytes(string relativePath)
        {
            _model.EnsureInitialized();
            if (Path.IsPathRooted(relativePath))
            {
                throw new InvalidDataException($"Image path must be relative: {relativePath}");
            }

            var root = Path.GetFullPath(_model.BaseContentPath) + Path.DirectorySeparatorChar;
            var filePath = Path.GetFullPath(Path.Combine(root, relativePath));
            if (!filePath.StartsWith(root, StringComparison.Ordinal))
            {
                throw new InvalidDataException($"Image path escapes Base Content Pack: {relativePath}");
            }
            var bytes = File.ReadAllBytes(filePath);
            _log.Write(new LogEntryData
            {
                Level = LogLevelType.DEBUG,
                Category = "Content",
                Source = "DataGatewayServiceImpl.ReadImageBytes",
                Event = "Loaded",
                Result = "Succeeded",
                Attributes = new Dictionary<string, object>
                {
                    ["Path"] = relativePath,
                    ["Bytes"] = bytes.Length
                }
            });
            return bytes;
        }

        public void Dispose()
        {
            CloseConnections("Dispose");
        }

        DataGatewayException CreateInitializationFailure(Exception exception, string operationId, string stage,
            string path)
        {
            Exception failure = exception;
            try
            {
                CloseConnections("InitializationFailed", operationId, stage);
            }
            catch (Exception cleanupException)
            {
                failure = new AggregateException(exception, cleanupException);
            }

            return new DataGatewayException($"Database initialization failed at {stage}: {path}", failure, stage);
        }

        void CloseConnections(string reason, string operationId = null, string stage = null)
        {
            var master = _model.MasterConnection;
            var save = _model.SaveConnection;
            _model.Dispose();
            _log.Write(new LogEntryData
            {
                Level = LogLevelType.DEBUG,
                Category = "Data",
                Source = "DataGatewayServiceImpl.CloseConnections",
                Event = "ConnectionsClosed",
                OperationId = operationId,
                Result = "Succeeded",
                Attributes = new Dictionary<string, object>
                {
                    ["Reason"] = reason,
                    ["Stage"] = stage,
                    ["MasterDatabasePath"] = _model.MasterDatabasePath,
                    ["SaveDatabasePath"] = _model.SaveDatabasePath,
                    ["MasterConnectionState"] = master?.State.ToString() ?? "NotOpened",
                    ["SaveConnectionState"] = save?.State.ToString() ?? "NotOpened",
                    ["IsInitialized"] = _model.IsInitialized
                }
            });
        }

        T ReadInitialized<T>(Func<T> read)
        {
            _model.EnsureInitialized();
            return read();
        }

        bool TryCreateSave(MasterMetadataData masterMetadata)
        {
            var directory = Path.GetDirectoryName(_model.SaveDatabasePath);
            Directory.CreateDirectory(directory);
            var temporaryPath = Path.Combine(directory, $"save.{Guid.NewGuid():N}.tmp");

            try
            {
                try
                {
                    OpenSaveConnection(temporaryPath, readOnly: false, failIfMissing: false);
                    _saveWriter.CreateSaveDatabase(masterMetadata);
                    ValidateSave();
                }
                finally
                {
                    _model.CloseSaveConnection();
                }

                try
                {
                    File.Move(temporaryPath, _model.SaveDatabasePath);
                    return true;
                }
                catch (IOException) when (File.Exists(_model.SaveDatabasePath))
                {
                    return false;
                }
            }
            finally
            {
                File.Delete(temporaryPath);
            }
        }

        SaveMetadataData ValidateSave(bool legacyRumble = false, SqliteTransaction transaction = null)
        {
            var metadata = _saveMetadataReader.Read();
            if (metadata.SchemaVersion != DataGatewayModel.SupportedSaveSchemaVersion)
            {
                throw new NotSupportedException($"Unsupported save schema version: {metadata.SchemaVersion}");
            }
            if (metadata.ClockSource != DataGatewayModel.SupportedClockSource)
            {
                throw new NotSupportedException(
                    $"Unsupported save clock source: {metadata.ClockSource ?? "(missing)"}");
            }

            var integrity = _reader.ReadSave("connection_sql.xml", "integrity_check", transaction: transaction);
            if (integrity.Count != 1 || !Equals(integrity[0]["integrity_check"], "ok"))
            {
                throw new InvalidDataException("save.db did not pass SQLite integrity_check.");
            }
            if (_reader.ReadSave("connection_sql.xml", "foreign_key_check", transaction: transaction).Count != 0)
            {
                throw new InvalidDataException("save.db contains invalid foreign key references.");
            }

            _playerSettingsReader.Read();
            ValidateSaveReferences(legacyRumble, transaction);
            return metadata;
        }

        MasterMetadataData OpenAndValidateMaster(string operationId, ref string stage)
        {
            stage = "OpenMaster";
            _model.OpenMasterConnection();
            ExecuteConnectionSql(_model.MasterConnection, "enable_foreign_keys");
            stage = "ValidateMaster";
            return ValidateMaster(operationId);
        }

        MasterMetadataData ValidateMaster(string operationId)
        {
            var integrity = _reader.ReadMaster("connection_sql.xml", "integrity_check");
            if (integrity.Count != 1 || !Equals(integrity[0]["integrity_check"], "ok"))
            {
                throw new InvalidDataException("master.db did not pass SQLite integrity_check.");
            }

            _reader.ValidateMasterStructure();
            var masterMetadata = _masterMetadataReader.Read();
            if (masterMetadata.PackId != "base")
            {
                throw new InvalidDataException($"Unsupported master pack ID: {masterMetadata.PackId}");
            }
            if (masterMetadata.SchemaVersion != DataGatewayModel.SupportedMasterSchemaVersion)
            {
                throw new NotSupportedException(
                    $"Unsupported master schema version: {masterMetadata.SchemaVersion}");
            }

            var attributes = new Dictionary<string, object>
            {
                ["DatabasePath"] = _model.MasterDatabasePath,
                ["PackId"] = masterMetadata.PackId,
                ["SchemaVersion"] = masterMetadata.SchemaVersion,
                ["ContentVersion"] = masterMetadata.ContentVersion,
                ["master_metadata"] = 1,
                ["equipment"] = _equipmentReader.ReadAll().Count,
                ["locations"] = _locationReader.ReadAll().Count,
                ["photo_variants"] = _photoVariantReader.ReadAll().Count,
                ["photo_layer_layouts"] = _photoLayerLayoutReader.ReadAll().Count,
                ["photo_default_equipment"] = _photoDefaultEquipmentReader.ReadAll().Count,
                ["equipment_speed"] = _equipmentSpeedReader.ReadAll().Count
            };
            if (_reader.ReadMaster("connection_sql.xml", "foreign_key_check").Count != 0)
            {
                throw new InvalidDataException("master.db contains invalid foreign key references.");
            }
            var invalidRows = _reader.ReadMaster("connection_sql.xml", "invalid_master_rows");
            if (invalidRows.Count != 0)
            {
                throw new InvalidDataException($"master.db violates its data contract: {invalidRows[0]["reason"]}");
            }
            _log.Write(new LogEntryData
            {
                Level = LogLevelType.DEBUG,
                Category = "MasterData",
                Source = "DataGatewayServiceImpl.ValidateMaster",
                Event = "Validated",
                OperationId = operationId,
                Result = "Succeeded",
                Attributes = attributes
            });
            return masterMetadata;
        }

        void ValidateSaveReferences(bool legacyRumble, SqliteTransaction transaction)
        {
            var equipmentIds = new HashSet<string>(_equipmentReader.ReadAll().Select(value => value.EquipmentId));
            var locationIds = new HashSet<string>(_locationReader.ReadAll().Select(value => value.LocationId));
            var photoVariantIds = new HashSet<string>(_photoVariantReader.ReadAll().Select(value => value.PhotoVariantId));

            foreach (var value in _ownedEquipmentReader.ReadAll())
            {
                RequireReference(equipmentIds, value.EquipmentId, "owned_equipment.equipment_id");
            }
            foreach (var value in _equippedItemReader.ReadAll())
            {
                RequireReference(equipmentIds, value.EquipmentId, "equipped_items.equipment_id");
            }
            foreach (var value in _albumPhotoReader.ReadAll())
            {
                RequireReference(equipmentIds, value.WeaponId, "album_photos.weapon_id");
                RequireReference(equipmentIds, value.ShieldId, "album_photos.shield_id");
                RequireReference(equipmentIds, value.AccessoryId, "album_photos.accessory_id");
                RequireReference(locationIds, value.LocationId, "album_photos.location_id");
                RequireReference(photoVariantIds, value.PhotoVariantId, "album_photos.photo_variant_id");
            }
            foreach (var value in _discoveredLocationReader.ReadAll())
            {
                RequireReference(locationIds, value.LocationId, "discovered_locations.location_id");
            }

            var rumble = legacyRumble ? _activeRumbleReader.ReadLegacy() : _activeRumbleReader.Read(transaction);
            if (rumble == null)
            {
                return;
            }
            RequireReference(equipmentIds, rumble.WeaponId, "active_rumble.weapon_id");
            RequireReference(equipmentIds, rumble.ShieldId, "active_rumble.shield_id");
            RequireReference(equipmentIds, rumble.AccessoryId, "active_rumble.accessory_id");
            RequireReference(locationIds, rumble.LocationId, "active_rumble.location_id");
            RequireReference(photoVariantIds, rumble.PhotoVariantId, "active_rumble.photo_variant_id");
            foreach (var rewardId in rumble.RewardEquipmentIds)
            {
                RequireReference(equipmentIds, rewardId, "active Rumble reward equipment ID");
            }
        }

        static void RequireReference(ISet<string> ids, string value, string column)
        {
            if (!ids.Contains(value))
            {
                throw new InvalidDataException($"Unknown master ID in {column}: {value}");
            }
        }

        void ExecuteConnectionSql(SqliteConnection connection, string sqlId)
        {
            using var command = connection.CreateCommand();
            command.CommandText = _sqlReader.ReadXml("connection_sql.xml", "update", sqlId);
            command.ExecuteNonQuery();
        }

        void OpenSaveConnection(string path, bool readOnly, bool failIfMissing = true)
        {
            _model.OpenSaveConnection(path, readOnly, failIfMissing);
            ExecuteConnectionSql(_model.SaveConnection, "enable_foreign_keys");
        }
    }
}
