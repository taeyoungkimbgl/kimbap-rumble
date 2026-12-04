using System;

namespace Scripts.Features.Dev
{
    public sealed class DevModel
    {
        private bool _modalBlocked;
        private bool _screenChanging;

        public bool IsEnabled { get; set; }
        public bool ContentVisible { get; private set; }
        public bool ActionsVisible { get; private set; } = true;
        public bool LogsVisible { get; private set; } = true;
        public bool MonitorVisible { get; private set; } = true;
        public bool FinishRumbleAvailable { get; private set; }
        public bool InputEnabled => IsEnabled && !_modalBlocked && !_screenChanging;

        public event Action Changed;
        public event Action FinishRumbleRequested;

        public void SetFinishRumbleAvailable(bool available)
        {
            if (FinishRumbleAvailable == available)
                return;

            FinishRumbleAvailable = available;
            Changed?.Invoke();
        }

        internal void RequestFinishRumble()
        {
            if (InputEnabled && ContentVisible && ActionsVisible && FinishRumbleAvailable)
                FinishRumbleRequested?.Invoke();
        }

        public void ToggleContent()
        {
            ContentVisible = !ContentVisible;
            Changed?.Invoke();
        }

        public void ToggleActions()
        {
            ActionsVisible = !ActionsVisible;
            Changed?.Invoke();
        }

        public void ToggleLogs()
        {
            LogsVisible = !LogsVisible;
            Changed?.Invoke();
        }

        public void ToggleMonitor()
        {
            MonitorVisible = !MonitorVisible;
            Changed?.Invoke();
        }

        public void SetModalBlocked(bool blocked)
        {
            _modalBlocked = blocked;
            Changed?.Invoke();
        }

        public void SetScreenChanging(bool changing)
        {
            _screenChanging = changing;
            Changed?.Invoke();
        }
    }
}
