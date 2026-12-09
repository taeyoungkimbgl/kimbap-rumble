using System.Collections.Generic;
using Scripts.Common.Core.StateMachine;

namespace Scripts.Scenes.SystemScene.StateMachine
{
    internal sealed class StateMachineModel
    {
        public Dictionary<SystemStateType, IState<SystemStateType>> SystemStates { get; } = new();
        public IState<SystemStateType> CurrentSystemState { get; set; }
    }

    public enum SystemStateType
    {
        PrepareSystem,
        LoadGameScene,
        Running,
        StartupFailed
    }
}
