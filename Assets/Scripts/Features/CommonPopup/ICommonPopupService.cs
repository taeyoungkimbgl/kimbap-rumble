using System;

namespace Scripts.Features.CommonPopup
{
    public interface ICommonPopupService
    {
        bool IsVisible { get; }
        event Action<bool> VisibilityChanged;
        void Show(MessagePopupContext context);
        void Show(CommonPopupContext context);
        void CloseMessage();
        void SetButtonsEnabled(bool leftEnabled, bool rightEnabled);
        void Close();
    }
}
