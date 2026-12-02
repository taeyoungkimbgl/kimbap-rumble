using System;
using UnityEngine;

namespace Scripts.Features.PhotoDetailScreen
{
    public sealed class PhotoDetailScreenModel : IDisposable
    {
        public bool IsOpen { get; private set; }
        public long PhotoId { get; private set; }
        public int ImageRequest { get; private set; }
        public Texture Image { get; private set; }
        public PhotoDetailScreenType Type { get; private set; } = PhotoDetailScreenType.Loading;
        public event Action Changed;
        public void Begin(long photoId)
        {
            IsOpen = true;
            PhotoId = photoId;
            ImageRequest++;
            Image = null;
            SetType(PhotoDetailScreenType.Loading);
        }
        public void SetType(PhotoDetailScreenType type)
        { Type = type; Changed?.Invoke(); }
        public void SetImage(int request, Texture image)
        {
            // Back, Retry and reentry can overtake image preparation.
            if (!IsOpen || request != ImageRequest) return;
            Image = image;
            SetType(PhotoDetailScreenType.Ready);
        }
        public void SetImageFailed(int request)
        {
            if (!IsOpen || request != ImageRequest) return;
            Image = null;
            SetType(PhotoDetailScreenType.ImageFailed);
        }
        public void Close()
        { IsOpen = false; ImageRequest++; Image = null; Changed?.Invoke(); }
        public void Dispose()
        { IsOpen = false; ImageRequest++; Image = null; Changed = null; }
    }
}
