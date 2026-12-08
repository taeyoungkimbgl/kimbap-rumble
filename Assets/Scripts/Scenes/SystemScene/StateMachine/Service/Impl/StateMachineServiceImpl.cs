using Scripts.Common.Core.StateMachine;
using Scripts.Common.Log;
using UnityEngine;
using VContainer;

namespace Scripts.Scenes.SystemScene.StateMachine.Service.Impl
{
    internal sealed class StateMachineServiceImpl : IStateMachineService
    {
        [Inject] StateMachineModel _model;
        [Inject] ILogService _log;

        public SystemStateType? CurrentState => _model.CurrentSystemState?.StateId;

        public void RegisterSystemState(IState<SystemStateType> state)
        {
            _model.SystemStates.TryAdd(state.StateId, state);
        }

        public void ChangeSystemState(SystemStateType type, bool allowReentry = false)
        {
            var currentState = _model.CurrentSystemState;
            if (currentState?.StateId == type && !allowReentry)
                return;

            if (!_model.SystemStates.TryGetValue(type, out var nextState))
            {
                Debug.LogError($"SystemScene state is not registered. state={type}");
                return;
            }

            currentState?.Exit();
            _model.CurrentSystemState = nextState;
            nextState.Enter();
            _log.Write(LogLevelType.DEBUG, "State", "StateMachineServiceImpl.ChangeSystemState",
                "Entered", $"Scene=SystemScene From={currentState?.StateId.ToString() ?? "None"} To={type}");
        }

        public void Stop()
        {
            var currentState = _model.CurrentSystemState;
            _model.CurrentSystemState = null;
            currentState?.Exit();
        }
    }
}
