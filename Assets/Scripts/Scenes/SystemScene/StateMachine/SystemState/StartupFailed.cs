using Scripts.Common.Core.StateMachine;
using VContainer;

namespace Scripts.Scenes.SystemScene.StateMachine.SystemState
{
    internal sealed class StartupFailed : IState<SystemStateType>
    {
        [Inject] SystemSceneView _view;

        public SystemStateType StateId => SystemStateType.StartupFailed;

        public void Enter()
        {
            _view.ShowStartupFailure();
        }

        public void Update() { }

        public void Exit() { }
    }
}
