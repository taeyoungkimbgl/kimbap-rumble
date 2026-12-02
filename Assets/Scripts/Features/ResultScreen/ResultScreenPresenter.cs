using System;
using VContainer.Unity;
using VContainer;

namespace Scripts.Features.ResultScreen
{
    public sealed class ResultScreenPresenter : IStartable, IDisposable
    {
        [Inject] ResultScreenModel _model;
        [Inject] ResultScreenView _view;
        [Inject] IResultScreenService _service;
        public void Start()
        { _model.Changed += Render; _view.RetryRequested += _service.Retry; Render(); }
        private void Render() => _view.Render(_model);
        public void Dispose()
        { _model.Changed -= Render; _view.RetryRequested -= _service.Retry; }
    }
}
