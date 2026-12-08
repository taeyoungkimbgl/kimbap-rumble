using Scripts.Common.Core.StateMachine;

namespace Scripts.Scenes.SystemScene.StateMachine.Service
{
    public interface IStateMachineService
    {
        SystemStateType? CurrentState { get; }
        void RegisterSystemState(IState<SystemStateType> state);
        void ChangeSystemState(SystemStateType type, bool allowReentry = false);
        void Stop();
    }
}
