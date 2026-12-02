using System;

namespace Scripts.Features.MessagePopup
{
    public sealed class MessagePopupContext
    {
        public string Title { get; }
        public string Message { get; }
        public string RightLabel { get; }
        public Action RightAction { get; }
        public bool RightEnabled { get; }
        public string LeftLabel { get; }
        public Action LeftAction { get; }
        public bool LeftEnabled { get; }
        public bool HasLeftButton => LeftLabel != null;

        public MessagePopupContext(string title, string message, string rightLabel,
            Action rightAction = null, bool rightEnabled = true, string leftLabel = null,
            Action leftAction = null, bool leftEnabled = true)
        {
            Title = title;
            Message = message;
            RightLabel = rightLabel;
            RightAction = rightAction;
            RightEnabled = rightEnabled;
            LeftLabel = leftLabel;
            LeftAction = leftAction;
            LeftEnabled = leftEnabled;
        }
    }
}
