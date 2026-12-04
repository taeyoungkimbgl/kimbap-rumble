using System.Collections.Generic;
using Scripts.Common.Log;
using UnityEngine;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Scenes.GameScene
{
    public class GameSceneServiceImpl : IGameSceneService
    {
        [Inject] ILogService _log;
        [Inject] GameSceneModel _model;

        public PlayerSettingsData StartupPlayerSettings => _model.StartupPlayerSettings;
        public bool Mute => _model.Mute;

        public void SetMute(bool mute)
        {
            AudioListener.volume = mute ? 0f : 1f;
            _model.Mute = mute;
            _log.Write(new LogEntryData
            {
                Level = LogLevelType.INFO,
                Category = "Settings",
                Source = "GameSceneServiceImpl.SetMute",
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

        public void CreatePlayer()
        {

        }

        public void CreateEnemies()
        {

        }

        public void CreateMaps()
        {

        }
    }
}
