using System;

namespace Scripts.Features.MessagePopup
{
    public sealed class MessagePopupModel : IDisposable
    {
        public MessagePopupContext Context { get; private set; }
        public bool LeftEnabled { get; private set; }
        public bool RightEnabled { get; private set; }
        public bool IsVisible => Context != null;

        public event Action Changed;
        public event Action<bool> VisibilityChanged;

        public void Show(MessagePopupContext context)
        {
            Context = context;
            LeftEnabled = context.HasLeftButton && context.LeftEnabled;
            RightEnabled = context.RightEnabled;
            Changed?.Invoke();
            VisibilityChanged?.Invoke(true);
        }

        public void SetButtonsEnabled(bool leftEnabled, bool rightEnabled)
        {
            if (!IsVisible)
                return;

            LeftEnabled = Context.HasLeftButton && leftEnabled;
            RightEnabled = rightEnabled;
            Changed?.Invoke();
        }

        public void Close()
        {
            if (!IsVisible)
                return;

            Context = null;
            LeftEnabled = false;
            RightEnabled = false;
            Changed?.Invoke();
            VisibilityChanged?.Invoke(false);
        }

        public void RequestLeft()
        {
            if (!IsVisible || !LeftEnabled)
                return;

            var action = Context.LeftAction;
            Close();
            action?.Invoke();
        }

        public void RequestRight()
        {
            if (!IsVisible || !RightEnabled)
                return;

            var action = Context.RightAction;
            Close();
            action?.Invoke();
        }

        public void Dispose()
        {
            Context = null;
            Changed = null;
            VisibilityChanged = null;
        }
    }
}
