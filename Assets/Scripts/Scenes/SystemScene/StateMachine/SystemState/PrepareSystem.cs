using System;
using System.Threading;
using System.Threading.Tasks;
using Scripts.Common.Core.StateMachine;
using Scripts.Common.Log;
using Scripts.Features.DataGateway;
using Scripts.Scenes.SystemScene.StateMachine.Service;
using VContainer;

namespace Scripts.Scenes.SystemScene.StateMachine.SystemState
{
    internal sealed class PrepareSystem : IState<SystemStateType>
    {
        [Inject] ISystemSceneService _systemScene;
        [Inject] SystemSceneView _view;
        [Inject] IStateMachineService _stateMachine;
        [Inject] ILogService _log;

        CancellationTokenSource _preparationLifetime;
        Task<SystemStateType> _preparation;

        public SystemStateType StateId => SystemStateType.PrepareSystem;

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
                await _systemScene.PrepareSystemAsync(cancellationToken);
                return SystemStateType.LoadGameScene;
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                _log.Write(LogLevelType.ERROR, "App", nameof(PrepareSystem), "StartupPreparationFailed",
                    exception: exception);
                if (exception is DataGatewayException { InitializationStage: not null })
                    _view.ShowStartupFailure("We couldn't load the game's data.", "Please close the game.");
                return SystemStateType.StartupFailed;
            }
        }
    }
}
