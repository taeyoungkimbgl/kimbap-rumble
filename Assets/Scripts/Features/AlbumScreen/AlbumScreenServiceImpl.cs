using System;
using System.Collections.Generic;
using System.Linq;
using Scripts.Features.GameAudio;
using Scripts.Features.DataGateway;
using Scripts.Common.Log;
using VContainer;
using UnityEngine;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.AlbumScreen
{
    public sealed class AlbumScreenServiceImpl : IAlbumScreenService
    {
        [Inject] ILogService _log;
        [Inject] IGameAudioService _audio;
        [Inject] AlbumScreenModel _model;
        [Inject] IDataGatewayService _data;
        public event Action Changed { add => _model.Changed += value; remove => _model.Changed -= value; }
        public event Action ImagesCleared
        { add => _model.ImagesCleared += value; remove => _model.ImagesCleared -= value; }
        public event Action<int, IReadOnlyList<AlbumPhotoData>> ImagesRequested
        { add => _model.ImagesRequested += value; remove => _model.ImagesRequested -= value; }
        public event Action<long, int> PhotoRequested;
        public AlbumScreenType Type => _model.Type;
        public int PhotoCount => _model.PhotoCount;
        public int Page => _model.Page;
        public int PageCount => _model.PageCount;
        public void Open(int page = 1)
        {
            var operation = _log.BeginOperation("Album", "AlbumScreenServiceImpl.Open",
                "Read", "GameScene", new Dictionary<string, object> { ["Page"] = page });
            _model.Begin();
            IReadOnlyList<AlbumPhotoData> photos;
            try { photos = _data.ReadAlbumPhotos(); }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
                _model.Fail();
                return;
            }
            _model.SetPhotos(photos, page);
            operation.Complete(attributes: new Dictionary<string, object> { ["PhotoCount"] = photos.Count });
        }
        public void Close() => _model.Close();
        public void Previous() => MovePage(-1);
        public void Next() => MovePage(1);

        private void MovePage(int offset)
        {
            var page = Page;
            _model.MovePage(offset);
            if (Page != page)
                _audio.PlayUiClick();
        }
        public void SelectPhoto(long photoId)
        {
            if (_model.IsOpen && Type == AlbumScreenType.Ready
                && _model.PagePhotos.Any(p => p.PhotoId == photoId))
                PhotoRequested?.Invoke(photoId, Page);
        }
        public bool SetImage(int request, long photoId, Texture image) => _model.SetImage(request, photoId, image);
        public void SetUnavailable(int request, long photoId) => _model.SetUnavailable(request, photoId);
    }
}
