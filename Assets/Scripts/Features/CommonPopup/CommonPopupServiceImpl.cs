using System;

namespace Scripts.Features.CommonPopup
{
    public sealed class CommonPopupServiceImpl : ICommonPopupService
    {
        private readonly CommonPopupModel _model;

        public CommonPopupServiceImpl(CommonPopupModel model) => _model = model;
        public bool IsVisible => _model.IsVisible;
        public event Action<bool> VisibilityChanged
        {
            add => _model.VisibilityChanged += value;
            remove => _model.VisibilityChanged -= value;
        }

        public void Show(MessagePopupContext context) => _model.Show(context);
        public void Show(CommonPopupContext context) => _model.Show(context);
        public void CloseMessage() => _model.CloseMessage();
        public void SetButtonsEnabled(bool leftEnabled, bool rightEnabled) => _model.SetButtonsEnabled(leftEnabled, rightEnabled);
        public void Close() => _model.Close();
    }
}
