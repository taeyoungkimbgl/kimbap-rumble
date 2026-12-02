using System;
using VContainer.Unity;
using VContainer;

namespace Scripts.Features.AlbumScreen
{
    public sealed class AlbumScreenPresenter : IStartable, IDisposable
    {
        [Inject] AlbumScreenModel _model;
        [Inject] AlbumScreenView _view;
        [Inject] IAlbumScreenService _service;
        public void Start()
        { _model.Changed += Render; _view.PhotoSelected += _service.SelectPhoto; Render(); }
        private void Render() => _view.Render(_model);
        public void Dispose()
        { _model.Changed -= Render; _view.PhotoSelected -= _service.SelectPhoto; }
    }
}
