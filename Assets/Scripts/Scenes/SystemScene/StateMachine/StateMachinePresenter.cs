using System;
using Scripts.Scenes.SystemScene.StateMachine.Service;
using Scripts.Scenes.SystemScene.StateMachine.SystemState;
using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.SystemScene.StateMachine
{
    internal sealed class StateMachinePresenter : IStartable, IDisposable
    {
        [Inject] IStateMachineService _service;

        [Inject] PrepareGame _prepareGame;
        [Inject] LoadGameScene _loadGameScene;
        [Inject] Running _running;
        [Inject] StartupFailed _startupFailed;

        public void Start()
        {
            _service.RegisterSystemState(_prepareGame);
            _service.RegisterSystemState(_loadGameScene);
            _service.RegisterSystemState(_running);
            _service.RegisterSystemState(_startupFailed);
        }

        public void Dispose() => _service.Stop();
    }
}
