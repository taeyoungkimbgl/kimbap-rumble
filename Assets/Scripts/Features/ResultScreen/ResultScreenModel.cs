using System;

namespace Scripts.Features.ResultScreen
{
    public sealed class ResultScreenModel : IDisposable
    {
        public bool IsOpen { get; private set; }
        public int Request { get; private set; }
        public ResultScreenType Type { get; private set; } = ResultScreenType.Loading;
        public ResultScreenContext Context { get; private set; }
        public event Action Changed;
        public void Begin()
        {
            IsOpen = true;
            Request++;
            Context = null;
            Type = ResultScreenType.Loading;
            Changed?.Invoke();
        }
        public void Complete(int request, ResultScreenContext context)
        {
            if (!IsOpen || request != Request || Type != ResultScreenType.Loading) return;
            Context = context;
            Type = ResultScreenType.Ready;
            Changed?.Invoke();
        }
        public void Fail(int request, bool saveFailed)
        {
            if (!IsOpen || request != Request || Type != ResultScreenType.Loading) return;
            Type = saveFailed ? ResultScreenType.SaveFailed : ResultScreenType.PreparationFailed;
            Changed?.Invoke();
        }
        public void Resume() { IsOpen = true; Changed?.Invoke(); }
        public void Close() { IsOpen = false; Request++; Changed?.Invoke(); }
        public void Reset() { Context = null; Type = ResultScreenType.Loading; Close(); }
        public void Dispose() { IsOpen = false; Request++; Context = null; Changed = null; }
    }
}
