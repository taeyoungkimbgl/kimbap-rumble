using System;
using System.Collections.Generic;
using System.Linq;
using Scripts.Features.DataGateway.Data;
using UnityEngine;

namespace Scripts.Features.PhotoDetailScreen
{
    public sealed class PhotoDetailScreenModel : IDisposable
    {
        private AlbumPhotoData[] _photos = Array.Empty<AlbumPhotoData>();
        private int _photoIndex = -1;

        public bool IsOpen { get; private set; }
        public long PhotoId { get; private set; }
        public int PhotoNumber => _photoIndex + 1;
        public int PhotoCount => _photos.Length;
        public bool CanPrevious => CanBrowse && _photoIndex > 0;
        public bool CanNext => CanBrowse && _photoIndex + 1 < PhotoCount;
        public int ImageRequest { get; private set; }
        public Texture Image { get; private set; }
        public PhotoDetailScreenType Type { get; private set; } = PhotoDetailScreenType.Loading;
        internal AlbumPhotoData CurrentPhoto => _photos[_photoIndex];
        private bool CanBrowse => IsOpen && PhotoNumber > 0
            && (Type == PhotoDetailScreenType.Ready || Type == PhotoDetailScreenType.ReadFailed
                || Type == PhotoDetailScreenType.ImageFailed);

        public event Action Changed;

        public void Begin(long photoId)
        {
            IsOpen = true;
            PhotoId = photoId;
            _photos = Array.Empty<AlbumPhotoData>();
            _photoIndex = -1;
            BeginCurrentPhoto();
        }

        public void SetPhotos(IReadOnlyList<AlbumPhotoData> photos)
        {
            _photos = photos.OrderByDescending(p => p.AcquiredUtcSeconds)
                .ThenByDescending(p => p.PhotoId).ToArray();
            _photoIndex = Array.FindIndex(_photos, p => p.PhotoId == PhotoId);
            Changed?.Invoke();
        }

        public bool MovePhoto(int offset)
        {
            if (offset < 0 ? !CanPrevious : !CanNext) return false;
            _photoIndex += offset;
            PhotoId = CurrentPhoto.PhotoId;
            BeginCurrentPhoto();
            return true;
        }

        public void BeginCurrentPhoto()
        {
            ImageRequest++;
            Image = null;
            SetType(PhotoDetailScreenType.Loading);
        }

        public void SetType(PhotoDetailScreenType type)
        {
            Type = type;
            Changed?.Invoke();
        }

        public bool SetImage(int request, Texture image)
        {
            // Back, Retry and photo changes invalidate earlier image requests.
            if (!IsOpen || request != ImageRequest) return false;
            Image = image;
            SetType(PhotoDetailScreenType.Ready);
            return true;
        }

        public void SetImageFailed(int request)
        {
            if (!IsOpen || request != ImageRequest) return;
            Image = null;
            SetType(PhotoDetailScreenType.ImageFailed);
        }

        public void Close()
        {
            Clear();
            Changed?.Invoke();
        }

        public void Dispose()
        {
            Clear();
            Changed = null;
        }

        private void Clear()
        {
            IsOpen = false;
            _photos = Array.Empty<AlbumPhotoData>();
            _photoIndex = -1;
            PhotoId = 0;
            ImageRequest++;
            Image = null;
        }
    }
}
