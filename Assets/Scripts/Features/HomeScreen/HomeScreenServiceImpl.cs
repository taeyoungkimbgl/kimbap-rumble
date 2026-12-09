using System;
using System.IO;
using System.Linq;
using Scripts.Constants;
using Scripts.Features.GameAudio;
using Scripts.Features.DataGateway;
using Scripts.Features.Localization;
using Scripts.Features.Rumble;
using UnityEngine;
using VContainer;
using Object = UnityEngine.Object;

namespace Scripts.Features.HomeScreen
{
    public sealed class HomeScreenServiceImpl : IHomeScreenService
    {
        private const string BodyImagePath = "Images/Characters/kimbap_default_front.png";

        [Inject] IGameAudioService _audio;
        [Inject] HomeScreenModel _model;
        [Inject] IDataGatewayService _data;
        [Inject] ILocalizationService _localization;

        public event Action Changed { add => _model.Changed += value; remove => _model.Changed -= value; }
        public event Action<int> StateRequested;
        public event Action<EquipmentType> InventoryRequested;
        public event Action MainActionRequested;
        public HomeScreenType Type => _model.Type;
        public bool InputEnabled => _model.InputEnabled;
        public void Open() { _model.Open(); StateRequested?.Invoke(_model.Request); }
        public void Close() => _model.Close();
        public void SetState(int request, HomeScreenType type, bool mainActionEnabled, bool inputEnabled,
            RumbleStatus? rumbleStatus = null)
        {
            if (!_model.IsOpen || request != _model.Request)
                return;

            var appearance = rumbleStatus.HasValue ? ReadAppearance(rumbleStatus.Value) : null;
            _model.SetState(type, mainActionEnabled, inputEnabled, rumbleStatus, appearance);
        }

        public void RequestInventory(EquipmentType type)
        {
            if (_model.IsOpen && _model.InputEnabled)
                InventoryRequested?.Invoke(type);
        }

        public void RequestMainAction()
        {
            if (!_model.IsOpen || !_model.MainActionEnabled)
                return;

            if (Type == HomeScreenType.LoadFailed)
            {
                _audio.PlayUiClick();
                Open();
            }
            else
                MainActionRequested?.Invoke();
        }

        private HomeScreenAppearance ReadAppearance(RumbleStatus status)
        {
            var items = status.Equipment;
            var weaponId = items.FirstOrDefault(item => item.SlotType == "weapon")?.EquipmentId ?? string.Empty;
            var shieldId = items.FirstOrDefault(item => item.SlotType == "shield")?.EquipmentId ?? string.Empty;
            var accessoryId = items.FirstOrDefault(item => item.SlotType == "accessory")?.EquipmentId ?? string.Empty;

            var current = _model.Appearance;
            if (current != null && current.Equipment[(int)EquipmentType.Weapon].EquipmentId == weaponId
                && current.Equipment[(int)EquipmentType.Shield].EquipmentId == shieldId
                && current.Equipment[(int)EquipmentType.Accessory].EquipmentId == accessoryId)
                return current;

            var appearance = new HomeScreenAppearance();
            try
            {
                appearance.Body = ReadSprite(BodyImagePath);
                appearance.Equipment[(int)EquipmentType.Weapon] = ReadSlot(weaponId);
                appearance.Equipment[(int)EquipmentType.Shield] = ReadSlot(shieldId);
                appearance.Equipment[(int)EquipmentType.Accessory] = ReadSlot(accessoryId);
                return appearance;
            }
            catch
            {
                appearance.Dispose();
                throw;
            }
        }

        private HomeScreenEquipment ReadSlot(string equipmentId)
        {
            if (equipmentId.Length == 0)
                return new HomeScreenEquipment(equipmentId, _localization.GetText("ui.gear.empty"), null, null);

            var equipment = _data.ReadEquipment(equipmentId);
            var name = _localization.GetText(equipment.NameKey);
            var icon = ReadSprite(equipment.ListIconImagePath);
            try
            {
                return new HomeScreenEquipment(equipmentId, name, icon, ReadSprite(equipment.HomeImagePath));
            }
            catch
            {
                HomeScreenAppearance.ReleaseSprite(icon);
                throw;
            }
        }

        private Sprite ReadSprite(string path)
        {
            var bytes = _data.ReadImageBytes(path);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
            try
            {
                if (!texture.LoadImage(bytes, markNonReadable: true))
                    throw new InvalidDataException($"Could not decode Home image: {path}");

                return TextureConvertor.TextureToSprite(texture);
            }
            catch
            {
                Object.Destroy(texture);
                throw;
            }
        }
    }
}
