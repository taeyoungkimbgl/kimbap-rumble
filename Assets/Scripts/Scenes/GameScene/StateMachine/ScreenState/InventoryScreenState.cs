using Scripts.Common.Core.StateMachine;
using Scripts.Features.GameAudio;
using Scripts.Features.Footer;
using Scripts.Features.Header;
using Scripts.Features.InventoryScreen;
using Scripts.Features.Localization;
using Scripts.Features.CommonPopup;
using Scripts.Scenes.GameScene.StateMachine.Service;
using VContainer;

namespace Scripts.Scenes.GameScene.StateMachine.ScreenState
{
    public class InventoryScreenState : IState<ScreenStateType>
    {
        [Inject] IGameAudioService _audio;
        [Inject] IHeaderService _header;
        [Inject] IFooterService _footer;
        [Inject] IInventoryScreenService _inventory;
        [Inject] ILocalizationService _localization;
        [Inject] ICommonPopupService _popup;
        [Inject] IStateMachineService _navigation;
        [Inject] StateMachineModel _model;

        public ScreenStateType StateId => ScreenStateType.Inventory;

        public void Enter()
        {
            _header.SetInputEnabled(false);
            _header.Apply(_localization.GetText("ui.header.inventory"), true);
            _header.BackRequested += OnBackRequested;
            _inventory.Changed += UpdateFooter;
            _inventory.LoadFailed += ShowLoadFailure;
            _inventory.EquipFailed += ShowEquipFailure;
            _inventory.Open(_model.InventoryCategory);
            _header.SetInputEnabled(true);
        }

        public void Update() => _inventory.RefreshIfNeeded();

        public void Exit()
        {
            _inventory.Changed -= UpdateFooter;
            _inventory.LoadFailed -= ShowLoadFailure;
            _inventory.EquipFailed -= ShowEquipFailure;
            _footer.DiscardScreen();
            _header.SetInputEnabled(false);
            _header.BackRequested -= OnBackRequested;
            _inventory.Close();
        }

        private void UpdateFooter() => _footer.Apply(new FooterContext(FooterType.Inventory,
            _localization.GetText("ui.button.equip"), _inventory.CanEquip, _inventory.Equip));

        private void ShowLoadFailure()
        {
            _popup.Show(new MessagePopupContext(
                _localization.GetText("ui.popup.gear_load_title"),
                _localization.GetText("ui.popup.retry_message"),
                _localization.GetText("ui.button.retry"),
                rightAction: _inventory.Retry,
                leftLabel: _localization.GetText("ui.button.back"),
                leftAction: OnBackRequested));
        }

        private void ShowEquipFailure()
        {
            _popup.Show(new MessagePopupContext(
                _localization.GetText("ui.popup.equip_title"),
                _localization.GetText("ui.popup.retry_message"),
                _localization.GetText("ui.button.ok"),
                rightAction: _audio.PlayUiClick));
        }

        private void OnBackRequested()
        {
            _navigation.ChangeScreenState(ScreenStateType.Home);
            _audio.PlayUiClick();
        }
    }
}
