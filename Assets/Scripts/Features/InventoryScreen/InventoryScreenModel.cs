using System;
using System.Collections.Generic;
using System.Linq;
using Scripts.Constants;
using Scripts.Features.DataGateway.Data;
using UnityEngine;

namespace Scripts.Features.InventoryScreen
{
    internal enum InventoryScreenType
    {
        Closed,
        Loading,
        LoadFailed,
        Ready,
        Equipping,
        EquipFailed
    }

    internal sealed class InventoryEquipment
    {
        internal EquipmentData Data { get; }
        internal EquipmentType Category { get; }
        internal string Name { get; }
        internal Sprite ListIcon { get; }
        internal Sprite DetailIcon { get; }
        internal bool HasQuickRumble { get; }

        internal InventoryEquipment(EquipmentData data, EquipmentType category, string name,
            Sprite listIcon, Sprite detailIcon, bool hasQuickRumble)
        {
            Data = data;
            Category = category;
            Name = name;
            ListIcon = listIcon;
            DetailIcon = detailIcon;
            HasQuickRumble = hasQuickRumble;
        }
    }

    public sealed class InventoryScreenModel : IDisposable
    {
        private IReadOnlyList<InventoryEquipment> _owned = Array.Empty<InventoryEquipment>();
        private Dictionary<EquipmentType, string> _equipped = new();

        public bool IsOpen => Type != InventoryScreenType.Closed;
        public EquipmentType Category { get; private set; }
        public event Action Changed;

        internal InventoryScreenType Type { get; private set; }
        internal IReadOnlyList<InventoryEquipment> Cards { get; private set; } = Array.Empty<InventoryEquipment>();
        internal InventoryEquipment Selected { get; private set; }
        internal bool IsLocked { get; private set; }
        internal string EquippedId => _equipped.TryGetValue(Category, out var equipmentId) ? equipmentId : null;
        internal bool CanBrowse => Type == InventoryScreenType.Ready || Type == InventoryScreenType.EquipFailed;
        internal bool CanEquip =>
            CanBrowse && !IsLocked && Selected != null && Selected.Data.EquipmentId != EquippedId;

        internal void BeginLoad(EquipmentType category)
        {
            ClearEquipment();
            Category = category;
            SetType(InventoryScreenType.Loading);
        }

        internal void ApplyEquipment(IReadOnlyList<InventoryEquipment> owned,
            Dictionary<EquipmentType, string> equipped, bool isLocked, string preferredId)
        {
            _owned = owned;
            _equipped = equipped;
            IsLocked = isLocked;
            ShowCategory(preferredId);
        }

        internal void SelectCategory(EquipmentType category)
        {
            Category = category;
            ShowCategory(null);
        }

        internal bool SelectEquipment(string equipmentId)
        {
            var selected = Cards.FirstOrDefault(card => card.Data.EquipmentId == equipmentId);
            if (selected == null)
                return false;

            Selected = selected;
            SetType(InventoryScreenType.Ready);
            return true;
        }

        internal void FailLoad() => SetType(InventoryScreenType.LoadFailed);
        internal void BeginEquip() => SetType(InventoryScreenType.Equipping);
        internal void FailEquip() => SetType(InventoryScreenType.EquipFailed);

        internal void CompleteEquip(string equipmentId)
        {
            _equipped[Category] = equipmentId;
            SetType(InventoryScreenType.Ready);
        }

        internal void Close()
        {
            ClearEquipment();
            SetType(InventoryScreenType.Closed);
        }

        public void Dispose()
        {
            ClearEquipment();
            Type = InventoryScreenType.Closed;
            Changed = null;
        }

        private void ShowCategory(string preferredId)
        {
            Cards = _owned.Where(card => card.Category == Category).ToArray();
            var selectedId = preferredId ?? EquippedId;
            Selected = Cards.FirstOrDefault(card => card.Data.EquipmentId == selectedId);
            SetType(InventoryScreenType.Ready);
        }

        private void SetType(InventoryScreenType type)
        {
            Type = type;
            Changed?.Invoke();
        }

        private void ClearEquipment()
        {
            _owned = Array.Empty<InventoryEquipment>();
            _equipped.Clear();
            Cards = _owned;
            Selected = null;
            IsLocked = false;
        }
    }
}
