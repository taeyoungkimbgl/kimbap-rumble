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
        long PhotoId { get; }
        int PhotoNumber { get; }
        int PhotoCount { get; }
        bool CanPrevious { get; }
        bool CanNext { get; }
        void Open(long photoId);
        void Previous();
        void Next();
        void Retry();
        void Close();
        bool SetImage(int request, Texture image);
        void SetImageFailed(int request);
    }
}
