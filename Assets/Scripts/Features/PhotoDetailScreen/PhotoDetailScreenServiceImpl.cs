using System;
using System.Collections.Generic;
using System.Linq;
using Scripts.Features.DataGateway;
using Scripts.Common.Log;
using VContainer;
using UnityEngine;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.PhotoDetailScreen
{
    public sealed class PhotoDetailScreenServiceImpl : IPhotoDetailScreenService
    {
        [Inject] ILogService _log;
        [Inject] PhotoDetailScreenModel _model;
        [Inject] IDataGatewayService _data;
        public event Action Changed { add => _model.Changed += value; remove => _model.Changed -= value; }
        public event Action<int, AlbumPhotoData> ImageRequested;
        public PhotoDetailScreenType Type => _model.Type;
        public void Open(long photoId)
        {
            var operation = _log.BeginOperation("Photo", "PhotoDetailScreenServiceImpl.Open",
                "Read", "GameScene", new Dictionary<string, object> { ["PhotoId"] = photoId });
            _model.Begin(photoId);
            IReadOnlyList<AlbumPhotoData> photos;
            try { photos = _data.ReadAlbumPhotos(); }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
                _model.SetType(PhotoDetailScreenType.ReadFailed);
                return;
            }
            var photo = photos.FirstOrDefault(p => p.PhotoId == photoId);
            if (photo == null)
            {
                operation.Complete("Missing", LogLevelType.WARN);
                _model.SetType(PhotoDetailScreenType.Missing);
                return;
            }
            operation.Complete();
            ImageRequested?.Invoke(_model.ImageRequest, photo);
        }
        public void Retry()
        {
            if (_model.IsOpen && Type == PhotoDetailScreenType.ReadFailed)
            {
                _log.Write(LogLevelType.INFO, "UI", "PhotoDetailScreenServiceImpl.Retry",
                    "Requested", "PhotoId=" + _model.PhotoId);
                Open(_model.PhotoId);
            }
        }
        public void Close() => _model.Close();
        public void SetImage(int request, Texture image) => _model.SetImage(request, image);
        public void SetImageFailed(int request) => _model.SetImageFailed(request);
    }
}
