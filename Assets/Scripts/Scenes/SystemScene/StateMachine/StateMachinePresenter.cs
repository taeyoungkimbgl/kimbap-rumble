using System;
using Scripts.Scenes.SystemScene.StateMachine.Service;
using Scripts.Scenes.SystemScene.StateMachine.SystemState;
using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.SystemScene.StateMachine
{
    internal sealed class StateMachinePresenter : IInitializable, IDisposable
    {
        [Inject] IStateMachineService _service;

        [Inject] PrepareSystem _prepareSystem;
        [Inject] LoadGameScene _loadGameScene;
        [Inject] Running _running;
        [Inject] StartupFailed _startupFailed;

        public void Initialize()
        {
            _service.RegisterSystemState(_prepareSystem);
            _service.RegisterSystemState(_loadGameScene);
            _service.RegisterSystemState(_running);
            _service.RegisterSystemState(_startupFailed);
        }

        public void Dispose() => _service.Stop();
    }
}
