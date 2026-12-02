using System;
using System.Collections.Generic;
using Scripts.Common.Log;
using UnityEngine;
using VContainer;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Scenes.GameScene
{
    public class GameSceneServiceImpl : IGameSceneService, IDisposable
    {
        [Inject] ILogService _log;
        [Inject] GameSceneModel _model;
        [Inject] GameSceneFactory _factory;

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

        public Texture2D AcquirePhoto(string photoVariantId)
        {
            if (_model.Photos.TryGetValue(photoVariantId, out var cached))
            {
                _model.Photos[photoVariantId] = (cached.Texture, cached.References + 1);
                return cached.Texture;
            }

            var photo = _factory.CreatePhoto(photoVariantId);
            _model.Photos.Add(photoVariantId, (photo, 1));
            return photo;
        }

        public void ReleasePhoto(string photoVariantId)
        {
            if (!_model.Photos.TryGetValue(photoVariantId, out var cached))
                return;

            if (cached.References > 1)
            {
                _model.Photos[photoVariantId] = (cached.Texture, cached.References - 1);
                return;
            }

            _model.Photos.Remove(photoVariantId);
            UnityEngine.Object.Destroy(cached.Texture);
        }

        public void Dispose()
        {
            foreach (var photo in _model.Photos.Values)
                UnityEngine.Object.Destroy(photo.Texture);
            _model.Photos.Clear();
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
