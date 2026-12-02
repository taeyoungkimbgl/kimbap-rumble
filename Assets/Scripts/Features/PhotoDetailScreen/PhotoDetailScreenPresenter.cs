using System;
using Scripts.Common.Log;
using Scripts.Features.DataGateway.Data;
using Scripts.Scenes.GameScene;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Scripts.Features.PhotoDetailScreen
{
    public sealed class PhotoDetailScreenPresenter : IStartable, IDisposable
    {
        [Inject] PhotoDetailScreenModel _model;
        [Inject] PhotoDetailScreenView _view;
        [Inject] IPhotoDetailScreenService _service;
        [Inject] IGameSceneService _photos;
        [Inject] ILogService _log;

        private string _photoVariantId;

        public void Start()
        {
            _model.Changed += Render;
            _view.RetryRequested += _service.Retry;
            _service.ImageRequested += OnImageRequested;
            Render();
        }

        public void Dispose()
        {
            _model.Changed -= Render;
            _view.RetryRequested -= _service.Retry;
            _service.ImageRequested -= OnImageRequested;
            ReleaseImage();
        }

        private void OnImageRequested(int request, AlbumPhotoData photo)
        {
            Texture2D image;
            try
            {
                image = _photos.AcquirePhoto(photo.PhotoVariantId);
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Photo", nameof(PhotoDetailScreenPresenter) + "." + nameof(OnImageRequested),
                    "PhotoPreparationFailed", $"PhotoId={photo.PhotoId}", exception: exception);
                _service.SetImageFailed(request);
                return;
            }

            _photoVariantId = photo.PhotoVariantId;
            _service.SetImage(request, image);
        }

        private void Render()
        {
            _view.Render(_model);
            if (!_model.IsOpen || _model.Type != PhotoDetailScreenType.Ready)
                ReleaseImage();
        }

        private void ReleaseImage()
        {
            if (_photoVariantId == null)
                return;

            _photos.ReleasePhoto(_photoVariantId);
            _photoVariantId = null;
        }
    }
}
