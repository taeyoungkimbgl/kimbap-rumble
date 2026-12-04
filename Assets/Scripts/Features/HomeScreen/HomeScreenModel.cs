using System;
using Scripts.Features.Rumble;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Scripts.Features.HomeScreen
{
    internal readonly struct HomeScreenEquipment
    {
        public string EquipmentId { get; }
        public string Name { get; }
        public Sprite Icon { get; }
        public Sprite CharacterLayer { get; }

        public HomeScreenEquipment(string equipmentId, string name, Sprite icon, Sprite characterLayer)
        {
            EquipmentId = equipmentId;
            Name = name;
            Icon = icon;
            CharacterLayer = characterLayer;
        }
    }

    internal sealed class HomeScreenAppearance : IDisposable
    {
        public Sprite Body { get; set; }
        public HomeScreenEquipment[] Equipment { get; } = new HomeScreenEquipment[3];

        public void Dispose()
        {
            ReleaseSprite(Body);
            foreach (var slot in Equipment)
            {
                ReleaseSprite(slot.Icon);
                ReleaseSprite(slot.CharacterLayer);
            }
        }

        internal static void ReleaseSprite(Sprite sprite)
        {
            if (sprite == null)
                return;

            Object.Destroy(sprite.texture);
            Object.Destroy(sprite);
        }
    }

    public sealed class HomeScreenModel : IDisposable
    {
        public bool IsOpen { get; private set; }
        public int Request { get; private set; }
        public HomeScreenType Type { get; private set; } = HomeScreenType.Loading;
        public bool MainActionEnabled { get; private set; }
        public bool InputEnabled { get; private set; }
        public RumbleStatus? RumbleStatus { get; private set; }
        internal HomeScreenAppearance Appearance { get; private set; }
        public event Action Changed;
        public void Open()
        {
            IsOpen = true;
            Request++;
            Type = HomeScreenType.Loading;
            MainActionEnabled = false;
            InputEnabled = false;
            RumbleStatus = null;
            PublishAppearance(null);
        }

        internal void SetState(HomeScreenType type, bool mainActionEnabled, bool inputEnabled,
            RumbleStatus? rumbleStatus, HomeScreenAppearance appearance)
        {
            Type = type;
            MainActionEnabled = mainActionEnabled;
            InputEnabled = inputEnabled;
            RumbleStatus = rumbleStatus;
            PublishAppearance(appearance);
        }

        public void Close()
        {
            IsOpen = false;
            Request++;
            RumbleStatus = null;
            PublishAppearance(null);
        }

        public void Dispose()
        {
            IsOpen = false;
            Request++;
            Changed = null;
            Appearance?.Dispose();
            Appearance = null;
        }

        private void PublishAppearance(HomeScreenAppearance appearance)
        {
            var previous = Appearance;
            Appearance = appearance;
            try
            {
                Changed?.Invoke();
            }
            finally
            {
                if (previous != appearance)
                    previous?.Dispose();
            }
        }
    }
}
