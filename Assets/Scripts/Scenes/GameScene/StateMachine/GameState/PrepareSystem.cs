using System;
using System.Collections.Generic;
using Scripts.Common.Core.StateMachine;
using Scripts.Common.Features.Config;
using Scripts.Common.Log;
using Scripts.Features.GameAudio;
using Scripts.Features.PhotoComposition;
using Scripts.Scenes.GameScene.StateMachine.Service;
using VContainer;

namespace Scripts.Scenes.GameScene.StateMachine.GameState
{
    internal sealed class PrepareSystem : IState<GameStateType>
    {
        [Inject] IGameAudioService _audio;
        [Inject] IPhotoCompositionService _photos;
        [Inject] IStateMachineService _stateMachine;
        [Inject] IConfigService _config;
        [Inject] ILogService _log;

        private bool _prepared;

        public GameStateType StateId => GameStateType.PrepareSystem;

        public void Enter()
        {
            var operation = _log.BeginOperation("App", nameof(PrepareSystem), "Initialize", "GameScene");
            try
            {
                _audio.PlayBgm();
                _photos.PrepareOwnedThumbnails();
                operation.Complete(attributes: new Dictionary<string, object>
                {
                    ["BootMode"] = _config.Mode.ToString()
                });
                _prepared = true;
            }
            catch (Exception exception)
            {
                operation.Complete("Failed", LogLevelType.ERROR, exception);
                throw;
            }
        }

        public void Update()
        {
            if (!_prepared)
                return;

            _stateMachine.ChangeGameState(GameStateType.Idle);
            _stateMachine.ChangeScreenState(ScreenStateType.Home);
        }

        public void Exit() => _prepared = false;
    }
}
