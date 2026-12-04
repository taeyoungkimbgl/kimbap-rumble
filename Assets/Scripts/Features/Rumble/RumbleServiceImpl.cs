using System;
using System.Collections.Generic;
using System.Linq;
using Scripts.Common.Log;
using Scripts.Common.Features.Config;
using Scripts.Features.DataGateway;
using Scripts.Features.DataGateway.Data;
using Scripts.Features.Rumble.Modules;
using VContainer;

namespace Scripts.Features.Rumble
{
    public sealed class RumbleServiceImpl : IRumbleService, IDisposable
    {
        readonly IDataGatewayService _data;
        readonly RumbleModel _model;
        readonly ILogService _log;
        readonly IConfigService _config;
        readonly Random _random = new();

        [Inject] public RumbleServiceImpl(IDataGatewayService data, RumbleModel model, ILogService log,
            IConfigService config)
        {
            _data = data;
            _model = model;
            _log = log;
            _config = config;
            _data.EquippedItemsChanged += ClearPendingStart;
        }

        public RumbleStatus ReadRumbleStatus(long? logicalUtcSeconds)
        {
            var active = _data.ReadActiveRumble();
            if (active != null && _model.LastObservedRumbleId != active.RumbleId)
            {
                _log.Write(LogLevelType.INFO, "Rumble", nameof(RumbleServiceImpl) + "." + nameof(ReadRumbleStatus),
                    "Restored", $"RumbleId={active.RumbleId:D}");
            }
            _model.LastObservedRumbleId = active?.RumbleId;
            return ReadStatus(active, logicalUtcSeconds);
        }

        public (RumbleStatus Status, bool SaveFailed) StartRumble(long confirmedUtcSeconds)
        {
            var active = _data.ReadActiveRumble();
            var status = ReadStatus(active, confirmedUtcSeconds);
            if (!status.CanStart)
            {
                if (status.HasUnreceivedRumble)
                    ClearPendingStart();
                return (status, false);
            }

            var candidate = _model.PendingStart == null
                ? SelectStart(status.Equipment, confirmedUtcSeconds)
                : RetryStart(_model.PendingStart, confirmedUtcSeconds);
            _model.PendingStart = candidate;
            var operation = _log.BeginOperation("Rumble", nameof(RumbleServiceImpl) + "." + nameof(StartRumble),
                "Start", "GameScene", new Dictionary<string, object>
                {
                    ["RumbleId"] = candidate.RumbleId.ToString("D")
                });

            try
            {
                _data.SaveActiveRumble(candidate, confirmedUtcSeconds);
            }
            catch (Exception exception)
            {
                try
                {
                    active = _data.ReadActiveRumble();
                }
                catch (Exception readException)
                {
                    operation.Complete("ReadFailed", LogLevelType.ERROR, new AggregateException(exception, readException));
                    throw;
                }

                if (active?.RumbleId == candidate.RumbleId)
                {
                    ClearPendingStart();
                    _model.LastObservedRumbleId = active.RumbleId;
                    operation.Complete("Recovered");
                    return (ReadStatus(active, confirmedUtcSeconds), false);
                }

                operation.Complete("SaveFailed", LogLevelType.ERROR, exception);
                status = ReadStatus(active, confirmedUtcSeconds);
                if (status.HasUnreceivedRumble)
                    ClearPendingStart();
                return (status, true);
            }

            ClearPendingStart();
            _model.LastObservedRumbleId = candidate.RumbleId;
            operation.Complete();
            return (ReadStatus(candidate, confirmedUtcSeconds), false);
        }

        public bool FinishRumbleDebug(long logicalUtcSeconds)
        {
            if (_config.Mode != BootType.Develop)
                return false;

            var active = _data.ReadActiveRumble();
            var completesUtcSeconds = logicalUtcSeconds + 1;
            if (active == null || active.IsReceived || completesUtcSeconds >= active.CompletesUtcSeconds)
                return false;

            return _data.ShortenRumbleCompletion(active.RumbleId, completesUtcSeconds);
        }

        public (Guid RumbleId, long ConfirmedUtcSeconds)? VerifyResult(long confirmedUtcSeconds)
        {
            var active = _data.ReadActiveRumble();
            if (active == null || active.IsReceived || confirmedUtcSeconds < active.CompletesUtcSeconds)
                return null;

            return (active.RumbleId, confirmedUtcSeconds);
        }

        RumbleStatus ReadStatus(ActiveRumbleData active, long? logicalUtcSeconds)
        {
            var unreceived = active != null && !active.IsReceived;
            if (!unreceived)
            {
                var type = logicalUtcSeconds.HasValue ? RumbleStatusType.Ready : RumbleStatusType.ReconnectRequired;
                return new RumbleStatus(type, false, _data.ReadEquippedItems());
            }

            var activeType = !logicalUtcSeconds.HasValue ? RumbleStatusType.ReconnectRequired
                : logicalUtcSeconds.Value < active.CompletesUtcSeconds ? RumbleStatusType.Rumbling
                : RumbleStatusType.ResultReady;
            var equipment = new[]
            {
                new EquippedItemData("weapon", active.WeaponId),
                new EquippedItemData("shield", active.ShieldId),
                new EquippedItemData("accessory", active.AccessoryId)
            };
            return new RumbleStatus(activeType, true, equipment);
        }

        ActiveRumbleData SelectStart(IReadOnlyList<EquippedItemData> equipment, long startedUtcSeconds)
        {
            var speedIds = new HashSet<string>(_data.ReadEquipmentSpeed().Select(value => value.EquipmentId));
            var quickCount = equipment.Count(item => speedIds.Contains(item.EquipmentId));
            var duration = RumbleCalculator.CalculateDurationSeconds(_random.Next(20, 41), quickCount);

            var locations = _data.ReadLocations();
            var location = locations[_random.Next(locations.Count)];
            var variants = _data.ReadPhotoVariants(location.LocationId);
            var photo = variants[_random.Next(variants.Count)];

            var owned = new HashSet<string>(_data.ReadOwnedEquipment().Select(item => item.EquipmentId));
            var rewards = _data.ReadEquipment().Where(item => !owned.Contains(item.EquipmentId))
                .OrderBy(item => item.SortOrder)
                .ThenBy(item => item.EquipmentId, StringComparer.Ordinal)
                .Where(_ => _random.NextDouble() < 0.30)
                .Select(item => item.EquipmentId)
                .ToArray();
            return new ActiveRumbleData(Guid.NewGuid(), startedUtcSeconds,
                RumbleCalculator.CalculateCompletionUtc(startedUtcSeconds, duration),
                equipment.Single(item => item.SlotType == "weapon").EquipmentId,
                equipment.Single(item => item.SlotType == "shield").EquipmentId,
                equipment.Single(item => item.SlotType == "accessory").EquipmentId,
                location.LocationId, photo.PhotoVariantId, rewards);
        }

        static ActiveRumbleData RetryStart(ActiveRumbleData candidate, long startedUtcSeconds)
        {
            var duration = candidate.CompletesUtcSeconds - candidate.StartedUtcSeconds;
            return new ActiveRumbleData(candidate.RumbleId, startedUtcSeconds,
                RumbleCalculator.CalculateCompletionUtc(startedUtcSeconds, duration), candidate.WeaponId,
                candidate.ShieldId, candidate.AccessoryId, candidate.LocationId, candidate.PhotoVariantId,
                candidate.RewardEquipmentIds);
        }

        void ClearPendingStart() => _model.PendingStart = null;

        public void Dispose()
        {
            _data.EquippedItemsChanged -= ClearPendingStart;
            ClearPendingStart();
        }
    }
}
