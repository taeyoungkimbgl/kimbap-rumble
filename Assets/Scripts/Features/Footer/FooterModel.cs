using System;

namespace Scripts.Features.Footer
{
    public sealed class FooterModel : IDisposable
    {
        private bool _modalBlocked;

        public FooterContext Context { get; private set; }
        public bool HoldDisplay { get; private set; }
        public bool InputEnabled => Context != null && !HoldDisplay && !_modalBlocked;
        public event Action Changed;

        public void Apply(FooterContext context)
        {
            Context = context;
            Changed?.Invoke();
        }

        public void BeginScreenChange()
        {
            HoldDisplay = true;
            Changed?.Invoke();
        }

        public void CompleteScreenChange()
        {
            HoldDisplay = false;
            Changed?.Invoke();
        }

        public void DiscardScreen()
        {
            Context = null;
            Changed?.Invoke();
        }

        public void SetModalBlocked(bool blocked)
        {
            _modalBlocked = blocked;
            Changed?.Invoke();
        }

        public void RequestFirst()
        {
            if (InputEnabled && Context.HasStandardActions && Context.FirstEnabled)
                Context.FirstAction?.Invoke();
        }

        public void RequestSecond()
        {
            if (InputEnabled && Context.HasSecondAction && Context.SecondEnabled)
                Context.SecondAction?.Invoke();
        }

        public void RequestPrevious()
        {
            if (InputEnabled && Context.Type == FooterType.Album && Context.PreviousEnabled)
                Context.PreviousAction?.Invoke();
        }

        public void RequestNext()
        {
            if (InputEnabled && Context.Type == FooterType.Album && Context.NextEnabled)
                Context.NextAction?.Invoke();
        }

        public void Dispose()
        {
            Context = null;
            Changed = null;
        }
    }
}
