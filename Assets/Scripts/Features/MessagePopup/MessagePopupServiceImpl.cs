using System;

namespace Scripts.Features.MessagePopup
{
    public sealed class MessagePopupServiceImpl : IMessagePopupService
    {
        private readonly MessagePopupModel _model;

        public MessagePopupServiceImpl(MessagePopupModel model) => _model = model;
        public bool IsVisible => _model.IsVisible;
        public event Action<bool> VisibilityChanged
        {
            add => _model.VisibilityChanged += value;
            remove => _model.VisibilityChanged -= value;
        }

        public void Show(MessagePopupContext context) => _model.Show(context);
        public void SetButtonsEnabled(bool leftEnabled, bool rightEnabled) => _model.SetButtonsEnabled(leftEnabled, rightEnabled);
        public void Close() => _model.Close();
    }
}
