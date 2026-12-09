using System;
using System.Collections.Generic;
using System.Linq;
using Scripts.Features.GameAudio;
using Scripts.Features.DataGateway;
using Scripts.Common.Log;
using VContainer;
using UnityEngine;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.PhotoDetailScreen
{
    public sealed class PhotoDetailScreenServiceImpl : IPhotoDetailScreenService
    {
        [Inject] IGameAudioService _audio;
        [Inject] ILogService _log;
        [Inject] PhotoDetailScreenModel _model;
        [Inject] IDataGatewayService _data;

        public event Action Changed { add => _model.Changed += value; remove => _model.Changed -= value; }
        public event Action<int, AlbumPhotoData> ImageRequested;
        public PhotoDetailScreenType Type => _model.Type;
        public long PhotoId => _model.PhotoId;
        public int PhotoNumber => _model.PhotoNumber;
        public int PhotoCount => _model.PhotoCount;
        public bool CanPrevious => _model.CanPrevious;
        public bool CanNext => _model.CanNext;

        public void Open(long photoId)
        {
            _model.Begin(photoId);
            ReadPhoto(refreshList: true);
        }

        public void Previous() => MovePhoto(-1, nameof(Previous));
        public void Next() => MovePhoto(1, nameof(Next));

        public void Retry()
        {
            if (!_model.IsOpen || Type != PhotoDetailScreenType.ReadFailed) return;
            _audio.PlayUiClick();
            _log.Write(LogLevelType.INFO, "UI", "PhotoDetailScreenServiceImpl.Retry",
                "Requested", "PhotoId=" + PhotoId);
            var refreshList = PhotoNumber == 0;
            _model.BeginCurrentPhoto();
            ReadPhoto(refreshList);
        }

        public void Close() => _model.Close();
        public bool SetImage(int request, Texture image) => _model.SetImage(request, image);
        public void SetImageFailed(int request) => _model.SetImageFailed(request);

        private void ReadPhoto(bool refreshList)
        {
            var photoId = PhotoId;
            var operation = _log.BeginOperation("Photo", "PhotoDetailScreenServiceImpl.ReadPhoto",
                "Read", "GameScene", new Dictionary<string, object> { ["PhotoId"] = photoId });
            IReadOnlyList<AlbumPhotoData> photos;
            try { photos = _data.ReadAlbumPhotos(); }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
                _model.SetType(PhotoDetailScreenType.ReadFailed);
                return;
            }

            if (refreshList) _model.SetPhotos(photos);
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

        private void MovePhoto(int offset, string action)
        {
            if (!_model.MovePhoto(offset)) return;
            _audio.PlayUiClick();
            _log.Write(LogLevelType.INFO, "UI", nameof(PhotoDetailScreenServiceImpl) + "." + action,
                "Requested", $"PhotoId={PhotoId} PhotoNumber={PhotoNumber}");
            ImageRequested?.Invoke(_model.ImageRequest, _model.CurrentPhoto);
        }
    }
}
