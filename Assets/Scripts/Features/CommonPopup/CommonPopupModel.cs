using System;

namespace Scripts.Features.CommonPopup
{
    public sealed class CommonPopupModel : IDisposable
    {
        private bool _standaloneMessage;

        public CommonPopupContext Context { get; private set; }
        public bool LeftEnabled { get; private set; }
        public bool RightEnabled { get; private set; }
        // A message can release its callbacks while its replacement keeps the modal open.
        public bool IsVisible { get; private set; }
        public bool MuteEnabled => Context != null
            && Context.Type == CommonPopupType.Settings && Context.MuteEnabled;

        public event Action Changed;
        public event Action<bool> VisibilityChanged;

        public void Show(MessagePopupContext context)
        {
            Apply(CommonPopupContext.ForMessage(context.Title, context.Message, context.RightLabel,
                context.RightAction, context.RightEnabled, context.LeftLabel,
                context.LeftAction, context.LeftEnabled), standaloneMessage: true);
        }

        public void Show(CommonPopupContext context) => Apply(context, standaloneMessage: false);

        private void Apply(CommonPopupContext context, bool standaloneMessage)
        {
            var wasVisible = IsVisible;
            Context = context;
            LeftEnabled = context.HasLeftButton && context.LeftEnabled;
            RightEnabled = context.RightEnabled;
            _standaloneMessage = standaloneMessage;
            IsVisible = true;
            Changed?.Invoke();
            if (!wasVisible)
                VisibilityChanged?.Invoke(true);
        }

        public void SetButtonsEnabled(bool leftEnabled, bool rightEnabled)
        {
            if (Context == null)
                return;

            LeftEnabled = Context.HasLeftButton && leftEnabled;
            RightEnabled = rightEnabled;
            Changed?.Invoke();
        }

        public void CloseMessage()
        {
            if (_standaloneMessage)
                Close();
        }

        public void Close()
        {
            if (!IsVisible)
                return;

            ClearContent();
            IsVisible = false;
            Changed?.Invoke();
            VisibilityChanged?.Invoke(false);
        }

        private void ClearContent()
        {
            Context = null;
            LeftEnabled = false;
            RightEnabled = false;
            _standaloneMessage = false;
        }

        public void RequestLeft()
        {
            if (!LeftEnabled)
                return;

            RequestAction(Context.LeftAction, Context.CloseOnLeft);
        }

        public void RequestRight()
        {
            if (!RightEnabled)
                return;

            RequestAction(Context.RightAction, Context.CloseOnRight);
        }

        public void RequestMute()
        {
            if (MuteEnabled)
                Context.MuteAction();
        }

        private void RequestAction(Action action, bool closeBeforeAction)
        {
            if (closeBeforeAction || action == null)
            {
                Close();
                action?.Invoke();
                return;
            }

            if (Context.Type != CommonPopupType.Message)
            {
                action();
                return;
            }

            // Remove the old message before handing the same modal to the caller.
            ClearContent();
            try
            {
                action();
            }
            finally
            {
                if (Context == null)
                    Close();
            }
        }

        public void Dispose()
        {
            ClearContent();
            IsVisible = false;
            Changed = null;
            VisibilityChanged = null;
        }
    }
}
