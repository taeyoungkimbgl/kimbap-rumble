using System;
using UnityEngine;

namespace Scripts.Features.CommonPopup
{
    public sealed class CommonPopupContext
    {
        public CommonPopupType Type { get; }
        public string Title { get; }
        public string RightLabel { get; }
        public Action RightAction { get; }
        public bool RightEnabled { get; }
        public bool CloseOnRight { get; }
        public string LeftLabel { get; }
        public Action LeftAction { get; }
        public bool LeftEnabled { get; }
        public bool CloseOnLeft { get; }
        public bool HasLeftButton => LeftLabel != null;

        public string Message { get; private set; }
        public string MuteLabel { get; private set; }
        public bool Muted { get; private set; }
        public bool MuteEnabled { get; private set; }
        public Action MuteAction { get; private set; }
        public string GuideDescription { get; private set; }
        public Sprite GuideImage { get; private set; }

        private CommonPopupContext(CommonPopupType type, string title, string rightLabel,
            Action rightAction, bool rightEnabled = true, string leftLabel = null,
            Action leftAction = null, bool leftEnabled = true,
            bool closeOnRight = false, bool closeOnLeft = false)
        {
            Type = type;
            Title = title;
            RightLabel = rightLabel;
            RightAction = rightAction;
            RightEnabled = rightEnabled;
            CloseOnRight = closeOnRight;
            LeftLabel = leftLabel;
            LeftAction = leftAction;
            LeftEnabled = leftEnabled;
            CloseOnLeft = closeOnLeft;
        }

        public static CommonPopupContext ForMessage(string title, string message, string rightLabel,
            Action rightAction = null, bool rightEnabled = true, string leftLabel = null,
            Action leftAction = null, bool leftEnabled = true,
            bool closeOnRight = true, bool closeOnLeft = true)
        {
            return new CommonPopupContext(CommonPopupType.Message, title, rightLabel,
                rightAction, rightEnabled, leftLabel, leftAction, leftEnabled,
                closeOnRight, closeOnLeft)
            {
                Message = message
            };
        }

        public static CommonPopupContext ForSettings(string title, string muteLabel, bool muted,
            Action muteAction, string closeLabel, Action closeAction,
            bool muteEnabled = true, bool closeEnabled = true)
        {
            return new CommonPopupContext(CommonPopupType.Settings, title, closeLabel,
                closeAction, closeEnabled)
            {
                MuteLabel = muteLabel,
                Muted = muted,
                MuteEnabled = muteEnabled,
                MuteAction = muteAction
            };
        }

        public static CommonPopupContext ForFirstTimeGuide(string title, string description,
            Sprite image, string closeLabel, Action closeAction, bool closeEnabled = true)
        {
            return new CommonPopupContext(CommonPopupType.FirstTimeGuide, title, closeLabel,
                closeAction, closeEnabled)
            {
                GuideDescription = description,
                GuideImage = image
            };
        }
    }
}
