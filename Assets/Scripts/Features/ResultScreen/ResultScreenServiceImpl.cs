using System;
using System.Collections.Generic;
using System.IO;
using Scripts.Common.Log;
using Scripts.Features.DataGateway;
using Scripts.Features.Localization;
using Scripts.Features.RewardReceipt;
using Scripts.Features.PhotoComposition;
using UnityEngine;
using VContainer;
using Object = UnityEngine.Object;

namespace Scripts.Features.ResultScreen
{
    public sealed class ResultScreenServiceImpl : IResultScreenService, IDisposable
    {
        [Inject] ResultScreenModel _model;
        [Inject] IPhotoCompositionService _photos;
        [Inject] IDataGatewayService _data;
        [Inject] ILocalizationService _localization;
        [Inject] ILogService _log;

        private readonly List<Sprite> _rewardIcons = new();
        private Guid _rumbleId;
        private long _confirmedUtcSeconds;
        private string _photoVariantId;

        public event Action Changed { add => _model.Changed += value; remove => _model.Changed -= value; }
        public event Action<int, Guid, long> PreparationRequested;
        public ResultScreenType Type => _model.Type;
        public bool CanPrepare => PreparationRequested != null;
        public long PhotoId => _model.Context.PhotoId;

        public void Open(Guid rumbleId, long confirmedUtcSeconds)
        {
            _rumbleId = rumbleId;
            _confirmedUtcSeconds = confirmedUtcSeconds;
            _model.Begin();
            ReleasePreparedAssets();
            PreparationRequested?.Invoke(_model.Request, _rumbleId, _confirmedUtcSeconds);
        }

        public void Resume() => _model.Resume();
        public void Close() => _model.Close();

        public void Reset()
        {
            _model.Reset();
            ReleasePreparedAssets();
        }

        public void Retry()
        {
            if (_model.IsOpen && (Type == ResultScreenType.SaveFailed || Type == ResultScreenType.PreparationFailed))
                Open(_rumbleId, _confirmedUtcSeconds);
        }

        public void Prepare(int request, RewardReceiptResult receipt)
        {
            ResultScreenContext context;
            try
            {
                var photo = _photos.AcquirePhoto(receipt.PhotoVariantId);
                _photoVariantId = receipt.PhotoVariantId;
                var rewards = new List<ResultScreenRewardContext>(receipt.RewardEquipmentIds.Count);
                foreach (var equipmentId in receipt.RewardEquipmentIds)
                    rewards.Add(PrepareReward(equipmentId));

                context = new ResultScreenContext(receipt.PhotoId, photo, rewards);
            }
            catch (Exception exception)
            {
                ReleasePreparedAssets();
                _log.Write(LogLevelType.ERROR, "Rewards", nameof(ResultScreenServiceImpl) + "." + nameof(Prepare),
                    "ResultPreparationFailed", $"RumbleId={_rumbleId:D}", exception: exception);
                Fail(request, saveFailed: false);
                return;
            }

            try
            {
                _photos.EnsureThumbnail(receipt.PhotoVariantId, context.Photo);
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Photo", nameof(ResultScreenServiceImpl) + "." + nameof(Prepare),
                    "ThumbnailPreparationFailed",
                    $"PhotoId={receipt.PhotoId} PhotoVariantId={receipt.PhotoVariantId}", exception: exception);
            }

            Complete(request, context);
        }

        public void Complete(int request, ResultScreenContext context) => _model.Complete(request, context);
        public void Fail(int request, bool saveFailed) => _model.Fail(request, saveFailed);
        public void Dispose() => ReleasePreparedAssets();

        private ResultScreenRewardContext PrepareReward(string equipmentId)
        {
            var equipment = _data.ReadEquipment(equipmentId);
            var name = _localization.GetText(equipment.NameKey);
            var bytes = _data.ReadImageBytes(equipment.ListIconImagePath);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
            try
            {
                if (!texture.LoadImage(bytes, markNonReadable: true))
                    throw new InvalidDataException($"Could not decode equipment icon: {equipment.ListIconImagePath}");

                var icon = TextureConvertor.TextureToSprite(texture);
                _rewardIcons.Add(icon);
                return new ResultScreenRewardContext(name, icon);
            }
            catch
            {
                Object.Destroy(texture);
                throw;
            }
        }

        private void ReleasePreparedAssets()
        {
            if (_photoVariantId != null)
            {
                _photos.ReleasePhoto(_photoVariantId);
                _photoVariantId = null;
            }

            foreach (var icon in _rewardIcons)
            {
                Object.Destroy(icon.texture);
                Object.Destroy(icon);
            }
            _rewardIcons.Clear();
        }
    }
}
