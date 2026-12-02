using System;
using Scripts.Features.Rumble;

namespace Scripts.Features.HomeScreen
{
    public sealed class HomeScreenModel : IDisposable
    {
        public bool IsOpen { get; private set; }
        public int Request { get; private set; }
        public HomeScreenType Type { get; private set; } = HomeScreenType.Loading;
        public bool MainActionEnabled { get; private set; }
        public bool InputEnabled { get; private set; }
        public RumbleStatus? RumbleStatus { get; private set; }
        public event Action Changed;
        public void Open()
        {
            IsOpen = true;
            Request++;
            Type = HomeScreenType.Loading;
            MainActionEnabled = false;
            InputEnabled = false;
            RumbleStatus = null;
            Changed?.Invoke();
        }

        public void SetState(int request, HomeScreenType type, bool mainActionEnabled, bool inputEnabled,
            RumbleStatus? rumbleStatus = null)
        {
            if (!IsOpen || request != Request) return;
            Type = type;
            MainActionEnabled = mainActionEnabled;
            InputEnabled = inputEnabled;
            RumbleStatus = rumbleStatus;
            Changed?.Invoke();
        }
        public void Close() { IsOpen = false; Request++; Changed?.Invoke(); }
        public void Dispose() { IsOpen = false; Request++; Changed = null; }
    }
}
