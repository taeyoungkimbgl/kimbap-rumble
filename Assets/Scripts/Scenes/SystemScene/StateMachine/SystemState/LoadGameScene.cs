using System;
using System.Threading;
using System.Threading.Tasks;
using Scripts.Common.Core.StateMachine;
using Scripts.Common.Log;
using Scripts.Scenes.SystemScene.StateMachine.Service;
using VContainer;

namespace Scripts.Scenes.SystemScene.StateMachine.SystemState
{
    internal sealed class LoadGameScene : IState<SystemStateType>
    {
        [Inject] ISystemSceneService _systemScene;
        [Inject] IStateMachineService _stateMachine;
        [Inject] ILogService _log;

        CancellationTokenSource _loadLifetime;
        Task<SystemStateType> _load;

        public SystemStateType StateId => SystemStateType.LoadGameScene;

        public void Enter()
        {
            _loadLifetime = new CancellationTokenSource();
            _load = LoadAsync(_loadLifetime.Token);
        }

        public void Update()
        {
            if (_load.IsCompleted)
                _stateMachine.ChangeSystemState(_load.GetAwaiter().GetResult());
        }

        public void Exit()
        {
            _loadLifetime.Cancel();
            _loadLifetime.Dispose();
        }

        async Task<SystemStateType> LoadAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _systemScene.LoadGameSceneAsync(cancellationToken);
                return SystemStateType.Running;
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                _log.Write(LogLevelType.ERROR, "App", nameof(LoadGameScene), "GameSceneLoadFailed",
                    exception: exception);
                return SystemStateType.StartupFailed;
            }
        }
    }
}
