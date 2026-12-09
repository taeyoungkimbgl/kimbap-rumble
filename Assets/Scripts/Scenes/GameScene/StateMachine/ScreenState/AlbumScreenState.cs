using System;
using System.Collections.Generic;
using Scripts.Common.Core.StateMachine;
using Scripts.Common.Log;
using Scripts.Features.GameAudio;
using Scripts.Features.AlbumScreen;
using Scripts.Features.DataGateway.Data;
using Scripts.Features.PhotoComposition;
using Scripts.Features.Footer;
using Scripts.Features.Header;
using Scripts.Features.CommonPopup;
using UnityEngine;
using VContainer;
using Scripts.Scenes.GameScene.StateMachine.Service;

namespace Scripts.Scenes.GameScene.StateMachine.ScreenState
{
    public class AlbumScreenState : IState<ScreenStateType>
    {
        [Inject] IGameAudioService _audio;
        [Inject] IHeaderService _header;
        [Inject] IFooterService _footer;
        [Inject] IAlbumScreenService _album;
        [Inject] IPhotoCompositionService _photos;
        [Inject] ICommonPopupService _popup;
        [Inject] IStateMachineService _navigation;
        [Inject] StateMachineModel _model;
        [Inject] ILogService _log;
        private readonly List<string> _thumbnailVariantIds = new();
        private AlbumScreenType _albumType;
        private int _albumFooterPage;

        public ScreenStateType StateId => ScreenStateType.Album;

        public void Enter()
        {
            _header.SetInputEnabled(false);
            _header.Apply("PHOTO ALBUM", true);
            _header.BackRequested += GoHome;
            _albumType = AlbumScreenType.Loading;
            _albumFooterPage = -1;
            _album.Changed += OnAlbumChanged;
            _album.ImagesCleared += ReleaseImages;
            _album.ImagesRequested += OnImagesRequested;
            _album.PhotoRequested += OnAlbumPhotoRequested;
            _album.Open(_model.AlbumPage);
        }

        public void Update() { }

        public void Exit()
        {
            _footer.DiscardScreen();
            _header.SetInputEnabled(false);
            _header.BackRequested -= GoHome;
            _album.Changed -= OnAlbumChanged;
            _album.ImagesRequested -= OnImagesRequested;
            _album.ImagesCleared -= ReleaseImages;
            _album.PhotoRequested -= OnAlbumPhotoRequested;
            _album.Close();
            ReleaseImages();
        }

        private void OnImagesRequested(int request, IReadOnlyList<AlbumPhotoData> photos)
        {
            foreach (var photo in photos)
            {
                Texture2D image;
                try
                {
                    image = _photos.AcquireThumbnail(photo.PhotoVariantId);
                }
                catch (Exception exception)
                {
                    _log.Write(LogLevelType.ERROR, "Photo", nameof(AlbumScreenState) + "." + nameof(OnImagesRequested),
                        "ThumbnailLoadFailed", $"PhotoId={photo.PhotoId}", exception: exception);
                    _album.SetUnavailable(request, photo.PhotoId);
                    continue;
                }

                if (_album.SetImage(request, photo.PhotoId, image))
                    _thumbnailVariantIds.Add(photo.PhotoVariantId);
                else
                    _photos.ReleaseThumbnail(photo.PhotoVariantId);
            }
        }

        private void ReleaseImages()
        {
            foreach (var photoVariantId in _thumbnailVariantIds)
                _photos.ReleaseThumbnail(photoVariantId);
            _thumbnailVariantIds.Clear();
        }

        private void GoHome()
        {
            _navigation.ChangeScreenState(ScreenStateType.Home);
            _audio.PlayUiClick();
            RecordAction("GoHome", "Destination=Home");
        }

        private void OnAlbumChanged()
        {
            var type = _album.Type;
            // A card image response must not cancel a page-button press.
            if (type == AlbumScreenType.Ready && type == _albumType && _album.Page == _albumFooterPage) return;
            _albumFooterPage = _album.Page;
            var ready = type == AlbumScreenType.Ready;
            _footer.Apply(new FooterContext(FooterType.Album,
                pageText: $"{_album.Page} / {_album.PageCount}", pageVisible: ready,
                previousEnabled: ready && _album.Page > 1, previousAction: PreviousAlbumPage,
                nextEnabled: ready && _album.Page < _album.PageCount, nextAction: NextAlbumPage));
            _header.SetInputEnabled(true);
            if (type == AlbumScreenType.Loading)
                _popup.Show(new MessagePopupContext("Loading album...", "Please wait.", "Loading...",
                    rightEnabled: false, leftLabel: "Back", leftAction: GoHome));
            else if (type == AlbumScreenType.LoadFailed && type != _albumType)
                _popup.Show(new MessagePopupContext("Couldn't load your album", "Please try again.", "Retry",
                    RetryAlbum, leftLabel: "Back", leftAction: GoHome));
            else if (ready && type != _albumType)
            {
                if (_album.PhotoCount == 0)
                    _popup.Show(new MessagePopupContext("Your album starts here!", "Rumble for your first photo.",
                        "OK", rightAction: _audio.PlayUiClick, leftLabel: "Back", leftAction: GoHome));
                else _popup.CloseMessage();
            }
            _albumType = type;
        }

        private void OnAlbumPhotoRequested(long photoId, int page)
        {
            _model.AlbumPage = page;
            _model.PhotoDetailId = photoId;
            _model.PhotoDetailReturnScreen = ScreenStateType.Album;
            _navigation.ChangeScreenState(ScreenStateType.PhotoDetail);
            _audio.PlayUiClick();
            RecordAction("ViewAlbumPhoto", $"PhotoId={photoId} Destination=PhotoDetail");
        }

        private void RetryAlbum()
        {
            _audio.PlayUiClick();
            _album.Open(_model.AlbumPage);
            RecordAction("RetryAlbum", $"Result=Requested Page={_model.AlbumPage}");
        }

        private void PreviousAlbumPage()
        {
            _album.Previous();
            RecordAction("PreviousAlbumPage", $"Page={_album.Page}");
        }

        private void NextAlbumPage()
        {
            _album.Next();
            RecordAction("NextAlbumPage", $"Page={_album.Page}");
        }

        private void RecordAction(string action, string detail)
        {
            _log.Write(LogLevelType.INFO, "UI", nameof(AlbumScreenState) + "." + action,
                "Requested", detail);
        }
    }
}
