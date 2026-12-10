using System;
using System.Linq;
using Mono.Data.Sqlite;
using VContainer;
using Scripts.Features.DataGateway.Data;
using Scripts.Features.DataGateway.Modules.Reader;

namespace Scripts.Features.DataGateway.Modules.Writer
{
    public sealed class DataGatewaySaveWriter
    {
        [Inject] DataGatewayModel _model;
        [Inject] DataGatewayWriter _writer;
        [Inject] EquipmentReader _equipmentReader;
        [Inject] SaveMetadataWriter _saveMetadataWriter;
        [Inject] PlayerSettingsWriter _playerSettingsWriter;
        [Inject] OwnedEquipmentWriter _ownedEquipmentWriter;
        [Inject] EquippedItemWriter _equippedItemWriter;
        [Inject] ActiveRumbleWriter _activeRumbleWriter;
        [Inject] AlbumPhotoWriter _albumPhotoWriter;
        [Inject] DiscoveredLocationWriter _discoveredLocationWriter;
        [Inject] ActiveRumbleReader _activeRumbleReader;
        [Inject] PhotoDefaultEquipmentReader _photoDefaultEquipmentReader;
        [Inject] SaveMetadataReader _saveMetadataReader;

        public void CreateSaveDatabase(MasterMetadataData masterMetadata)
        {
            var initialEquipment = _equipmentReader.ReadInitialOwned();

            Execute(transaction =>
            {
                _writer.ExecuteScript("v003_create_save.sql", transaction);
                _activeRumbleWriter.CreateTables(transaction);
                _saveMetadataWriter.Insert(new SaveMetadataData(
                    DataGatewayModel.SupportedSaveSchemaVersion,
                    masterMetadata.ContentVersion,
                    DataGatewayModel.SupportedClockSource,
                    createdUtcSeconds: 0,
                    updatedUtcSeconds: 0,
                    logicalUtcSeconds: 0), transaction);

                foreach (var equipment in initialEquipment)
                {
                    _ownedEquipmentWriter.Insert(
                        new OwnedEquipmentData(equipment.EquipmentId, acquiredUtcSeconds: 0), transaction);
                }

                foreach (var slot in new[] { "weapon", "shield", "accessory" })
                {
                    var initial = initialEquipment.Single(value => value.SlotType == slot);
                    _equippedItemWriter.Upsert(
                        new EquippedItemData(slot, initial.EquipmentId), transaction);
                }
            });
        }

        public void Migrate(int currentVersion)
        {
            const int albumSchemaVersion = 2;
            try
            {
                Execute(transaction =>
                {
                    for (var version = currentVersion + 1;
                         version <= albumSchemaVersion;
                         version++)
                    {
                        _writer.ExecuteMigration(version, transaction);
                    }
                });
            }
            catch (Exception exception)
            {
                throw new DataGatewayException(
                    $"Could not migrate save data to schema version {albumSchemaVersion}.",
                    exception);
            }
        }

        public void UpgradeRumbleSchema(Action<SqliteTransaction> validate)
        {
            Execute(transaction =>
            {
                if (_activeRumbleReader.UsesLegacySchema(transaction))
                    _activeRumbleWriter.UpgradeLegacy(transaction);
                validate(transaction);
            });
        }

        public bool SaveEquippedItem(EquippedItemData item, long? logicalUtcSeconds)
        {
            var changed = false;
            Execute(transaction =>
            {
                EnsureNoUnreceivedRumble(transaction);
                changed = _equippedItemWriter.Upsert(item, transaction);
                if (logicalUtcSeconds is long utc)
                    _saveMetadataWriter.UpdateTime(utc, utc, transaction);
            });
            return changed;
        }

        public void SaveActiveRumble(ActiveRumbleData rumble, long logicalUtcSeconds)
        {
            Execute(transaction =>
            {
                EnsureNoUnreceivedRumble(transaction);
                _activeRumbleWriter.Upsert(rumble, transaction);
                _saveMetadataWriter.UpdateTime(
                    logicalUtcSeconds,
                    logicalUtcSeconds,
                    transaction);
            });
        }

        public bool ShortenRumbleCompletion(Guid rumbleId, long completesUtcSeconds)
        {
            var changed = false;
            Execute(transaction => changed = _activeRumbleWriter.ShortenCompletion(
                rumbleId, completesUtcSeconds, transaction));
            return changed;
        }

        public (ActiveRumbleData Received, bool Changed) SaveRumbleResult(RumbleResultSaveData result)
        {
            ActiveRumbleData received = null;
            var changed = false;
            Execute(transaction =>
            {
                var active = _activeRumbleReader.Read(transaction);
                if (active == null || active.RumbleId != result.RumbleId
                    || result.ConfirmedUtcSeconds < active.CompletesUtcSeconds)
                {
                    throw new DataGatewayException("The requested Rumble is unavailable or incomplete.", null);
                }

                if (active.IsReceived)
                {
                    received = active;
                    return;
                }

                var receivedUtc = result.ConfirmedUtcSeconds;
                var photoEquipment = _photoDefaultEquipmentReader.ReadAll()
                    .ToDictionary(item => item.SlotType, item => item.EquipmentId);
                var photo = new AlbumPhotoData(0, receivedUtc, photoEquipment["weapon"],
                    photoEquipment["shield"], photoEquipment["accessory"], active.LocationId, active.PhotoVariantId);

                foreach (var equipmentId in active.RewardEquipmentIds)
                    _ownedEquipmentWriter.Insert(new OwnedEquipmentData(equipmentId, receivedUtc), transaction);

                var photoId = _albumPhotoWriter.Insert(photo, transaction);
                _discoveredLocationWriter.Insert(new DiscoveredLocationData(active.LocationId, receivedUtc), transaction);
                _activeRumbleWriter.MarkReceived(active.RumbleId, receivedUtc, photoId, transaction);

                var metadata = _saveMetadataReader.Read(transaction);
                _saveMetadataWriter.UpdateTime(
                    Math.Max(metadata.LogicalUtcSeconds, receivedUtc),
                    Math.Max(metadata.UpdatedUtcSeconds, receivedUtc),
                    transaction);
                received = _activeRumbleReader.Read(transaction);
                changed = true;
            });
            return (received, changed);
        }

        public void SaveMute(bool mute)
        {
            Execute(transaction => _playerSettingsWriter.UpdateMute(mute, transaction));
        }

        public void SaveLogicalUtc(long logicalUtcSeconds, long updatedUtcSeconds)
        {
            Execute(transaction => _saveMetadataWriter.UpdateTime(
                logicalUtcSeconds,
                updatedUtcSeconds,
                transaction));
        }

        public void SaveBaseContentVersion(int contentVersion)
        {
            Execute(transaction => _saveMetadataWriter.UpdateBaseContentVersion(
                contentVersion,
                transaction));
        }

        void EnsureNoUnreceivedRumble(SqliteTransaction transaction)
        {
            if (_activeRumbleReader.HasUnreceived(transaction))
                throw new DataGatewayException("An unreceived Rumble is already saved.", null);
        }

        void Execute(Action<SqliteTransaction> operation)
        {
            using var transaction = _model.SaveConnection.BeginTransaction();
            try
            {
                operation(transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
