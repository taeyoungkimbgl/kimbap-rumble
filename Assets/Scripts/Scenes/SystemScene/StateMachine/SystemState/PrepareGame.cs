using System;
using System.Threading;
using System.Threading.Tasks;
using Scripts.Common.Core.StateMachine;
using Scripts.Common.Log;
using Scripts.Scenes.SystemScene.StateMachine.Service;
using VContainer;

namespace Scripts.Scenes.SystemScene.StateMachine.SystemState
{
    internal sealed class PrepareGame : IState<SystemStateType>
    {
        [Inject] ISystemSceneService _systemScene;
        [Inject] IStateMachineService _stateMachine;
        [Inject] ILogService _log;

        CancellationTokenSource _preparationLifetime;
        Task<SystemStateType> _preparation;

        public SystemStateType StateId => SystemStateType.PrepareGame;

        public void Enter()
        {
            _preparationLifetime = new CancellationTokenSource();
            _preparation = PrepareAsync(_preparationLifetime.Token);
        }

        public void Update()
        {
            if (_preparation.IsCompleted)
                _stateMachine.ChangeSystemState(_preparation.GetAwaiter().GetResult());
        }

        public void Exit()
        {
            _preparationLifetime.Cancel();
            _preparationLifetime.Dispose();
        }

        async Task<SystemStateType> PrepareAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _systemScene.PrepareGameAsync(cancellationToken);
                return SystemStateType.LoadGameScene;
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                _log.Write(LogLevelType.ERROR, "App", nameof(PrepareGame), "StartupPreparationFailed",
                    exception: exception);
                return SystemStateType.StartupFailed;
            }
        }
    }
}
