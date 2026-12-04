using System;
using Scripts.Constants;
using UnityEngine;
using VContainer.Unity;
using VContainer;

namespace Scripts.Features.HomeScreen
{
    public sealed class HomeScreenPresenter : IStartable, IDisposable
    {
        [Inject] HomeScreenModel _model;
        [Inject] HomeScreenView _view;
        [Inject] IHomeScreenService _service;
        public void Start()
        {
            _model.Changed += Render;
            _view.EquipmentRequested += _service.RequestInventory;
            _view.MainActionRequested += _service.RequestMainAction;
            Render();
        }
        private void Render()
        {
            var appearance = _model.Appearance;
            // Layer origins are top-left coordinates in the shared 1024 px artwork.
            RenderCharacterLayer(0, appearance?.Body, Vector2.zero);
            RenderEquipment(appearance, EquipmentType.Weapon, 1, new Vector2(39, 265));
            RenderEquipment(appearance, EquipmentType.Shield, 2, new Vector2(746, 463));
            RenderEquipment(appearance, EquipmentType.Accessory, 3, new Vector2(229, 138));

            _view.SetVisible(_model.IsOpen);
            _view.RenderState(_model.Type, _model.MainActionEnabled, _model.InputEnabled,
                _model.RumbleStatus?.HasUnreceivedRumble == true);
        }

        private void RenderEquipment(HomeScreenAppearance appearance, EquipmentType type, int layer, Vector2 origin)
        {
            var equipment = appearance?.Equipment[(int)type];
            _view.SetEquipment(type, equipment?.EquipmentId ?? string.Empty,
                equipment?.Name ?? string.Empty, equipment?.Icon);
            RenderCharacterLayer(layer, equipment?.CharacterLayer, origin);
        }

        private void RenderCharacterLayer(int layer, Sprite sprite, Vector2 origin)
        {
            if (sprite == null)
            {
                _view.SetCharacterLayer(layer, null, Vector2.zero, Vector2.zero, 0f, layer);
                return;
            }

            const float artworkSize = 1024f;
            const float artworkCenter = artworkSize / 2f;
            const float scale = 640f / artworkSize;
            var sourceSize = sprite.rect.size;
            var sourceCenter = origin + sourceSize / 2f;
            var position = new Vector2(sourceCenter.x - artworkCenter, artworkCenter - sourceCenter.y) * scale;
            _view.SetCharacterLayer(layer, sprite, position, sourceSize * scale, 0f, layer);
        }

        public void Dispose()
        {
            _model.Changed -= Render;
            _view.EquipmentRequested -= _service.RequestInventory;
            _view.MainActionRequested -= _service.RequestMainAction;
        }
    }
}
