using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.AlbumScreen
{
    public sealed class AlbumScreenModel : IDisposable
    {
        private AlbumPhotoData[] _photos = Array.Empty<AlbumPhotoData>();
        private readonly Dictionary<long, Texture> _images = new();
        private readonly HashSet<long> _unavailable = new();
        public bool IsOpen { get; private set; }
        public AlbumScreenType Type { get; private set; } = AlbumScreenType.Loading;
        public int PhotoCount => _photos.Length;
        public int PageCount => (PhotoCount + 14) / 15;
        public int Page { get; private set; }
        public int ImageRequest { get; private set; }
        public IReadOnlyList<AlbumPhotoData> PagePhotos { get; private set; } = Array.Empty<AlbumPhotoData>();
        public event Action Changed;
        public event Action ImagesCleared;
        public event Action<int, IReadOnlyList<AlbumPhotoData>> ImagesRequested;

        public void Begin()
        {
            IsOpen = true;
            Type = AlbumScreenType.Loading;
            ResetImages();
            Changed?.Invoke();
            ImagesCleared?.Invoke();
        }

        public void SetPhotos(IReadOnlyList<AlbumPhotoData> photos, int page)
        {
            _photos = photos.OrderByDescending(p => p.AcquiredUtcSeconds)
                .ThenByDescending(p => p.PhotoId).ToArray();
            Type = AlbumScreenType.Ready;
            ShowPage(PhotoCount == 0 ? 0 : Mathf.Clamp(page, 1, PageCount));
        }

        public void Fail()
        {
            Type = AlbumScreenType.LoadFailed;
            Changed?.Invoke();
        }

        public void MovePage(int offset)
        {
            if (Type != AlbumScreenType.Ready || PageCount == 0) return;
            var page = Page + offset;
            if (page < 1 || page > PageCount) return;
            ShowPage(page);
        }

        private void ShowPage(int page)
        {
            ResetImages();
            Page = page;
            PagePhotos = page == 0 ? Array.Empty<AlbumPhotoData>()
                : _photos.Skip((page - 1) * 15).Take(15).ToArray();
            Changed?.Invoke();
            // Clear every card texture before releasing the previous page.
            ImagesCleared?.Invoke();
            if (PagePhotos.Count > 0) ImagesRequested?.Invoke(ImageRequest, PagePhotos);
        }

        public Texture GetImage(long photoId) => _images.TryGetValue(photoId, out var image) ? image : null;
        public bool IsUnavailable(long photoId) => _unavailable.Contains(photoId);

        public bool SetImage(int request, long photoId, Texture image)
        {
            // Page changes and leaving Album invalidate outstanding image responses.
            if (!IsOpen || request != ImageRequest) return false;
            _images[photoId] = image;
            _unavailable.Remove(photoId);
            Changed?.Invoke();
            return true;
        }

        public void SetUnavailable(int request, long photoId)
        {
            if (!IsOpen || request != ImageRequest) return;
            _images.Remove(photoId);
            _unavailable.Add(photoId);
            Changed?.Invoke();
        }

        public void Close()
        {
            IsOpen = false;
            ResetImages();
            Changed?.Invoke();
            ImagesCleared?.Invoke();
        }

        private void ResetImages()
        {
            ImageRequest++;
            _images.Clear();
            _unavailable.Clear();
            PagePhotos = Array.Empty<AlbumPhotoData>();
        }

        public void Dispose()
        {
            IsOpen = false;
            ResetImages();
            Changed = null;
            ImagesCleared = null;
            ImagesRequested = null;
        }
    }
}
