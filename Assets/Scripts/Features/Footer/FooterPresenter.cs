using System;
using VContainer.Unity;
using VContainer;

namespace Scripts.Features.Footer
{
    public sealed class FooterPresenter : IStartable, IDisposable
    {
        [Inject] FooterModel _model;
        [Inject] FooterView _view;

        public void Start()
        {
            _model.Changed += Render;
            _view.FirstClicked += _model.RequestFirst;
            _view.SecondClicked += _model.RequestSecond;
            _view.PreviousClicked += _model.RequestPrevious;
            _view.NextClicked += _model.RequestNext;
            Render();
        }

        public void Dispose()
        {
            _model.Changed -= Render;
            _view.FirstClicked -= _model.RequestFirst;
            _view.SecondClicked -= _model.RequestSecond;
            _view.PreviousClicked -= _model.RequestPrevious;
            _view.NextClicked -= _model.RequestNext;
        }

        private void Render()
        {
            if (_model.HoldDisplay)
                _view.DisableInput();
            else
                _view.Render(_model.Context, _model.InputEnabled);
        }
    }
}
