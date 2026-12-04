using System;
using System.Collections.Generic;
using UnityEngine;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.AlbumScreen
{
    public interface IAlbumScreenService
    {
        event Action Changed;
        event Action ImagesCleared;
        event Action<int, IReadOnlyList<AlbumPhotoData>> ImagesRequested;
        event Action<long, int> PhotoRequested;
        AlbumScreenType Type { get; }
        int PhotoCount { get; }
        int Page { get; }
        int PageCount { get; }
        void Open(int page = 1);
        void Close();
        void Previous();
        void Next();
        void SelectPhoto(long photoId);
        bool SetImage(int request, long photoId, Texture image);
        void SetUnavailable(int request, long photoId);
    }
}
