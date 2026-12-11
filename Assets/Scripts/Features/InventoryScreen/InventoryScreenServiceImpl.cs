using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Scripts.Common.Log;
using Scripts.Constants;
using Scripts.Features.GameAudio;
using Scripts.Features.DataGateway;
using Scripts.Features.DataGateway.Data;
using Scripts.Features.Localization;
using Scripts.Features.OnlineTime;
using UnityEngine;
using VContainer;
using Object = UnityEngine.Object;

namespace Scripts.Features.InventoryScreen
{
    public sealed class InventoryScreenServiceImpl : IInventoryScreenService, IDisposable
    {
        [Inject] IGameAudioService _audio;
        [Inject] InventoryScreenModel _model;
        [Inject] IDataGatewayService _data;
        [Inject] IOnlineTimeService _time;
        [Inject] ILocalizationService _localization;
        [Inject] ILogService _log;

        private readonly List<Sprite> _icons = new();
        private bool _rumbleChanged;

        public event Action Changed
        {
            add => _model.Changed += value;
            remove => _model.Changed -= value;
        }

        public event Action LoadFailed;
        public event Action EquipFailed;

        public bool CanEquip => !_rumbleChanged && _model.CanEquip;

        public void Open(EquipmentType category)
        {
            _data.RumbleChanged += OnRumbleChanged;
            Load(category, null);
        }

        public void Close()
        {
            _data.RumbleChanged -= OnRumbleChanged;
            _rumbleChanged = false;
            _model.Close();
            ReleaseIcons();
        }

        public void SelectCategory(EquipmentType category)
        {
            if (_model.CanBrowse && category != _model.Category)
            {
                _model.SelectCategory(category);
                _audio.PlayUiClick();
            }
        }

        public void SelectEquipment(string equipmentId, EquipmentType category)
        {
            if (_model.CanBrowse && category == _model.Category && _model.SelectEquipment(equipmentId))
                _audio.PlayUiClick();
        }

        public void Retry()
        {
            if (_model.Type == InventoryScreenType.LoadFailed)
            {
                _audio.PlayUiClick();
                Load(_model.Category, null);
            }
        }

        public void Equip()
        {
            if (!CanEquip)
                return;

            var selected = _model.Selected.Data;
            _model.BeginEquip();
            try
            {
                long? utc = _time.IsLogicalUtcAvailable ? _time.GetCurrentLogicalUtcSeconds() : null;
                _data.SaveEquippedItem(new EquippedItemData(selected.SlotType, selected.EquipmentId), utc);
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Equipment", nameof(InventoryScreenServiceImpl) + "." + nameof(Equip),
                    "EquipFailed", $"EquipmentId={selected.EquipmentId}", exception: exception);
                _model.FailEquip();
                EquipFailed?.Invoke();
                return;
            }

            _model.CompleteEquip(selected.EquipmentId);
            _audio.PlayEquip();
        }

        public void RefreshIfNeeded()
        {
            if (!_rumbleChanged)
                return;

            _rumbleChanged = false;
            if (_model.CanBrowse)
                Load(_model.Category, _model.Selected?.Data.EquipmentId);
        }

        public void Dispose()
        {
            _data.RumbleChanged -= OnRumbleChanged;
            ReleaseIcons();
        }

        private void OnRumbleChanged() => _rumbleChanged = true;

        private void Load(EquipmentType category, string preferredId)
        {
            _model.BeginLoad(category);
            ReleaseIcons();

            var owned = new List<InventoryEquipment>();
            Dictionary<EquipmentType, string> equipped;
            bool isLocked;
            try
            {
                var master = _data.ReadEquipment().ToDictionary(item => item.EquipmentId);
                var quickRumbleIds = new HashSet<string>(_data.ReadEquipmentSpeed().Select(item => item.EquipmentId));
                equipped = _data.ReadEquippedItems().ToDictionary(item => ParseCategory(item.SlotType),
                    item => item.EquipmentId);
                isLocked = _data.ReadActiveRumble() is { IsReceived: false };

                var items = _data.ReadOwnedEquipment()
                    .Select(item => master[item.EquipmentId])
                    .OrderBy(item => item.SortOrder)
                    .ThenBy(item => item.EquipmentId, StringComparer.Ordinal);
                foreach (var item in items)
                {
                    owned.Add(new InventoryEquipment(item, ParseCategory(item.SlotType), _localization.GetText(item.NameKey),
                        ReadIcon(item.ListIconImagePath), ReadIcon(item.DetailIconImagePath),
                        quickRumbleIds.Contains(item.EquipmentId)));
                }
            }
            catch (Exception exception)
            {
                ReleaseIcons();
                _log.Write(LogLevelType.ERROR, "Equipment", nameof(InventoryScreenServiceImpl) + "." + nameof(Load),
                    "InventoryLoadFailed", $"Category={category}", exception: exception);
                _model.FailLoad();
                LoadFailed?.Invoke();
                return;
            }

            _model.ApplyEquipment(owned, equipped, isLocked, preferredId);
        }

        private Sprite ReadIcon(string path)
        {
            var bytes = _data.ReadImageBytes(path);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
            try
            {
                if (!texture.LoadImage(bytes, markNonReadable: true))
                    throw new InvalidDataException($"Could not decode equipment icon: {path}");

                var icon = TextureConvertor.TextureToSprite(texture);
                _icons.Add(icon);
                return icon;
            }
            catch
            {
                Object.Destroy(texture);
                throw;
            }
        }

        private void ReleaseIcons()
        {
            foreach (var icon in _icons)
            {
                Object.Destroy(icon.texture);
                Object.Destroy(icon);
            }

            _icons.Clear();
        }

        private static EquipmentType ParseCategory(string slot) => slot switch
        {
            "weapon" => EquipmentType.Weapon,
            "shield" => EquipmentType.Shield,
            "accessory" => EquipmentType.Accessory,
            _ => throw new InvalidDataException($"Unknown equipment slot: {slot}")
        };
    }
}
