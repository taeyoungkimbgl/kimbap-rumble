using System;
using VContainer;

namespace Scripts.Features.Header
{
    public class HeaderServiceImpl : IHeaderService
    {
        [Inject] HeaderModel _model;

        public event Action BackRequested
        {
            add => _model.BackRequested += value;
            remove => _model.BackRequested -= value;
        }

        public void Apply(string title, bool backVisible)
        {
            _model.Apply(title, backVisible);
        }

        public void SetInputEnabled(bool enabled)
        {
            _model.SetInputEnabled(enabled);
        }
    }
}
