using System.Collections.Generic;
using Scripts.Common.Log;
using Scripts.Features.DataGateway.Data;
using UnityEngine;
using VContainer;

namespace Scripts.Features.GameSettings
{
    internal sealed class GameSettingsServiceImpl : IGameSettingsService
    {
        [Inject] ILogService _log;
        [Inject] GameSettingsModel _model;

        public bool Mute => _model.Mute;

        public void Initialize(PlayerSettingsData settings)
        {
            var mute = settings.Mute;
            AudioListener.volume = mute ? 0f : 1f;
            _model.Mute = mute;
            _log.Write(new LogEntryData
            {
                Level = LogLevelType.INFO,
                Category = "Settings",
                Source = nameof(GameSettingsServiceImpl) + "." + nameof(Initialize),
                Event = "MuteApplied",
                Scene = "GameScene",
                Result = "Succeeded",
                Attributes = new Dictionary<string, object>
                {
                    ["Mute"] = _model.Mute,
                    ["AudioListenerVolume"] = AudioListener.volume
                }
            });
        }
    }
}
