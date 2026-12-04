using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Scripts.Common.Log;
using Scripts.Features.DataGateway;
using Scripts.Features.DataGateway.Data;
using Scripts.Features.PhotoComposition.Modules;
using UnityEngine;
using VContainer;

namespace Scripts.Features.PhotoComposition
{
    public sealed class PhotoCompositionServiceImpl : IPhotoCompositionService, IDisposable
    {
        [Inject] PhotoCompositionModel _model;
        [Inject] PhotoCompositionFactory _factory;
        [Inject] PhotoCompositionThumbnailFactory _thumbnailFactory;
        [Inject] ThumbnailReader _thumbnailReader;
        [Inject] ThumbnailWriter _thumbnailWriter;
        [Inject] IDataGatewayService _data;
        [Inject] ILogService _log;

        public Texture2D AcquirePhoto(string photoVariantId)
        {
            if (_model.Photos.TryGetValue(photoVariantId, out var cached))
            {
                _model.Photos[photoVariantId] = (cached.Texture, cached.References + 1);
                return cached.Texture;
            }

            var photo = _factory.CreatePhoto(photoVariantId);
            _model.Photos.Add(photoVariantId, (photo, 1));
            return photo;
        }

        public void ReleasePhoto(string photoVariantId)
        {
            if (!_model.Photos.TryGetValue(photoVariantId, out var cached))
                return;

            if (cached.References > 1)
            {
                _model.Photos[photoVariantId] = (cached.Texture, cached.References - 1);
                return;
            }

            _model.Photos.Remove(photoVariantId);
            UnityEngine.Object.Destroy(cached.Texture);
        }

        public void EnsureThumbnail(string photoVariantId, Texture source)
        {
            var path = GetThumbnailPath(photoVariantId);
            if (_thumbnailReader.Exists(path))
                return;

            _thumbnailWriter.Write(path, _thumbnailFactory.CreatePng(source));
        }

        public Texture2D AcquireThumbnail(string photoVariantId)
        {
            if (_model.Thumbnails.TryGetValue(photoVariantId, out var cached))
            {
                _model.Thumbnails[photoVariantId] = (cached.Texture, cached.References + 1);
                return cached.Texture;
            }

            var thumbnail = _thumbnailReader.Read(GetThumbnailPath(photoVariantId));
            _model.Thumbnails.Add(photoVariantId, (thumbnail, 1));
            return thumbnail;
        }

        public void ReleaseThumbnail(string photoVariantId)
        {
            if (!_model.Thumbnails.TryGetValue(photoVariantId, out var cached))
                return;

            if (cached.References > 1)
            {
                _model.Thumbnails[photoVariantId] = (cached.Texture, cached.References - 1);
                return;
            }

            _model.Thumbnails.Remove(photoVariantId);
            UnityEngine.Object.Destroy(cached.Texture);
        }

        public void PrepareOwnedThumbnails()
        {
            IReadOnlyList<AlbumPhotoData> photos;
            try
            {
                photos = _data.ReadAlbumPhotos();
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Photo",
                    nameof(PhotoCompositionServiceImpl) + "." + nameof(PrepareOwnedThumbnails),
                    "ThumbnailListReadFailed", exception: exception);
                return;
            }

            foreach (var photo in photos)
            {
                try
                {
                    if (_thumbnailReader.Exists(GetThumbnailPath(photo.PhotoVariantId)))
                        continue;

                    var image = AcquirePhoto(photo.PhotoVariantId);
                    try
                    {
                        EnsureThumbnail(photo.PhotoVariantId, image);
                    }
                    finally
                    {
                        ReleasePhoto(photo.PhotoVariantId);
                    }
                }
                catch (Exception exception)
                {
                    _log.Write(LogLevelType.ERROR, "Photo",
                        nameof(PhotoCompositionServiceImpl) + "." + nameof(PrepareOwnedThumbnails),
                        "ThumbnailPreparationFailed",
                        $"PhotoId={photo.PhotoId} PhotoVariantId={photo.PhotoVariantId}", exception: exception);
                }
            }
        }

        private string GetThumbnailPath(string photoVariantId)
        {
            if (_model.ThumbnailDirectory == null)
            {
                var master = _data.ReadMasterMetadata();
                _model.ThumbnailDirectory = Path.Combine(Application.persistentDataPath,
                    "cache", "photo-thumbnails", master.PackId,
                    master.ContentVersion.ToString(CultureInfo.InvariantCulture), "thumb-v1");
            }

            return Path.Combine(_model.ThumbnailDirectory, photoVariantId + ".png");
        }

        public void Dispose()
        {
            foreach (var photo in _model.Photos.Values)
                UnityEngine.Object.Destroy(photo.Texture);
            _model.Photos.Clear();
            foreach (var thumbnail in _model.Thumbnails.Values)
                UnityEngine.Object.Destroy(thumbnail.Texture);
            _model.Thumbnails.Clear();
        }
    }
}
