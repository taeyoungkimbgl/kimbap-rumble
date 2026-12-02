using System;

namespace Scripts.Features.MessagePopup
{
    public interface IMessagePopupService
    {
        bool IsVisible { get; }
        event Action<bool> VisibilityChanged;
        void Show(MessagePopupContext context);
        void SetButtonsEnabled(bool leftEnabled, bool rightEnabled);
        void Close();
    }
}
