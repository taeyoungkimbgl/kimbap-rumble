using System;
using Scripts.Features.Localization;
using VContainer;
using VContainer.Unity;

namespace Scripts.Features.InventoryScreen
{
    public sealed class InventoryScreenPresenter : IStartable, IDisposable
    {
        [Inject] InventoryScreenModel _model;
        [Inject] InventoryScreenView _view;
        [Inject] IInventoryScreenService _service;
        [Inject] ILocalizationService _localization;

        public void Start()
        {
            _view.SetLabels(_localization.GetText("ui.home.weapon"), _localization.GetText("ui.home.shield"),
                _localization.GetText("ui.home.accessory"), _localization.GetText("ui.gear.equipped"),
                _localization.GetText("ui.button.retry_upper"));
            _model.Changed += Render;
            _view.CategoryRequested += _service.SelectCategory;
            _view.EquipmentSelected += _service.SelectEquipment;
            _view.RetryRequested += _service.Retry;
            Render();
        }

        public void Dispose()
        {
            _model.Changed -= Render;
            _view.CategoryRequested -= _service.SelectCategory;
            _view.EquipmentSelected -= _service.SelectEquipment;
            _view.RetryRequested -= _service.Retry;
        }

        private void Render()
        {
            _view.SetVisible(_model.IsOpen);
            if (!_model.IsOpen)
                return;

            _view.SetCategory(_model.Category);
            var loadFailed = _model.Type == InventoryScreenType.LoadFailed;
            _view.SetInputEnabled(_model.CanBrowse || loadFailed);

            switch (_model.Type)
            {
                case InventoryScreenType.Loading:
                    _view.ShowListMessage(_localization.GetText("ui.home.loading"), retryVisible: false);
                    return;
                case InventoryScreenType.LoadFailed:
                    _view.ShowListMessage(_localization.GetText("ui.popup.gear_load_title"), retryVisible: true);
                    return;
            }

            var cards = _model.Cards;
            if (cards.Count == 0)
            {
                _view.ShowListMessage(_localization.GetText("ui.gear.empty"), retryVisible: false);
                return;
            }

            _view.ShowEquipment();
            var selected = _model.Selected;
            var equippedId = _model.EquippedId;
            for (var index = 0; index < _view.CardCapacity; index++)
            {
                if (index >= cards.Count)
                {
                    _view.HideCard(index);
                    continue;
                }

                var card = cards[index];
                _view.SetCard(index, card.Data.EquipmentId, card.Category, card.Name, card.ListIcon,
                    card == selected, card.Data.EquipmentId == equippedId);
            }

            _view.SetPreview(selected?.DetailIcon, selected?.Name, GetDescription(selected),
                GetSelectionStatus(selected, equippedId));
        }

        private string GetDescription(InventoryEquipment selected)
        {
            if (_model.Type == InventoryScreenType.EquipFailed)
                return _localization.GetText("ui.popup.equip_title");

            return selected?.HasQuickRumble == true
                ? _localization.GetText("ability.quick_rumble.description") : string.Empty;
        }

        private string GetSelectionStatus(InventoryEquipment selected, string equippedId)
        {
            if (_model.IsLocked)
                return _localization.GetText("ui.gear.locked");

            if (selected == null)
                return null;

            return _localization.GetText(selected.Data.EquipmentId == equippedId
                ? "ui.gear.equipped" : "ui.gear.select_hint");
        }
    }
}
