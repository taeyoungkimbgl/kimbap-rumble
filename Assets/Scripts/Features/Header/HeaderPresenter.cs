using System;
using VContainer.Unity;
using VContainer;

namespace Scripts.Features.Header
{
    public class HeaderPresenter : IStartable, IDisposable
    {
        [Inject] HeaderModel _model;
        [Inject] HeaderView _view;

        public void Start()
        {
            _model.Changed += Render;
            _view.BackClicked += OnBackClicked;
            Render();
        }

        public void Dispose()
        {
            _model.Changed -= Render;
            _view.BackClicked -= OnBackClicked;
        }

        private void Render()
        {
            _view.Render(_model.Title, _model.BackVisible, _model.InputEnabled);
        }

        private void OnBackClicked()
        {
            _model.RequestBack();
        }
    }
}
