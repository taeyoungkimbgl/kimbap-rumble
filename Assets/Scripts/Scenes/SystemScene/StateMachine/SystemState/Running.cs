using Scripts.Common.Core.StateMachine;
using Scripts.Common.Log;
using VContainer;

namespace Scripts.Scenes.SystemScene.StateMachine.SystemState
{
    internal sealed class Running : IState<SystemStateType>
    {
        [Inject] ILogService _log;

        public SystemStateType StateId => SystemStateType.Running;

        public void Enter()
        {
            _log.Write(LogLevelType.INFO, "App", nameof(Running), "StartupSucceeded");
        }

        public void Update() { }

        public void Exit() { }
    }
}
