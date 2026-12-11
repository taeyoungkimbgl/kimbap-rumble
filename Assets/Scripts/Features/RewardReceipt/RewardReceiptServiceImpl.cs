using System;
using Scripts.Common.Log;
using Scripts.Features.DataGateway;
using Scripts.Features.DataGateway.Data;
using Scripts.Features.GameAudio;
using VContainer;

namespace Scripts.Features.RewardReceipt
{
    public sealed class RewardReceiptServiceImpl : IRewardReceiptService
    {
        [Inject] IDataGatewayService _data;
        [Inject] ILogService _log;
        [Inject] IGameAudioService _audio;

        public RewardReceiptResult Receive(Guid rumbleId, long confirmedUtcSeconds)
        {
            var previous = _data.ReadActiveRumble();
            ActiveRumbleData received;
            try
            {
                received = _data.SaveRumbleResult(new RumbleResultSaveData(rumbleId, confirmedUtcSeconds));
            }
            catch (Exception saveException)
            {
                try
                {
                    received = _data.ReadActiveRumble();
                }
                catch (Exception readException)
                {
                    throw new AggregateException(saveException, readException);
                }

                if (received == null || received.RumbleId != rumbleId || !received.IsReceived
                    || confirmedUtcSeconds < received.CompletesUtcSeconds)
                    throw;

                _log.Write(LogLevelType.INFO, "Rewards", nameof(RewardReceiptServiceImpl) + "." + nameof(Receive),
                    "ReceiptRecovered", $"RumbleId={rumbleId:D}");
            }

            var result = new RewardReceiptResult(received.AlbumPhotoId.Value, received.PhotoVariantId,
                received.RewardEquipmentIds);
            if (previous is { IsReceived: false } && previous.RumbleId == rumbleId)
                _audio.PlayReward();

            return result;
        }
    }
}
