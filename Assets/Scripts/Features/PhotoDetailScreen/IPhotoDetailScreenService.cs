using System;
using UnityEngine;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.PhotoDetailScreen
{
    public interface IPhotoDetailScreenService
    {
        event Action Changed;
        event Action<int, AlbumPhotoData> ImageRequested;
        PhotoDetailScreenType Type { get; }
        void Open(long photoId);
        void Retry();
        void Close();
        void SetImage(int request, Texture image);
        void SetImageFailed(int request);
    }
}
