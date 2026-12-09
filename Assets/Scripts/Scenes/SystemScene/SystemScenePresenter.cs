using System;
using Scripts.Common.Log;
using Scripts.Scenes.SystemScene.StateMachine;
using Scripts.Scenes.SystemScene.StateMachine.Service;
using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.SystemScene
{
    public class SystemScenePresenter : IPostStartable, IDisposable
    {
        [Inject] IStateMachineService _stateMachine;
        [Inject] ISystemSceneService _systemScene;
        [Inject] SystemSceneView _view;
        [Inject] ILogService _log;

        bool _wasPaused;
        bool _shuttingDown;

        public void PostStart()
        {
            _view.ApplicationPauseChanged += OnApplicationPauseChanged;
            _view.ShutdownRequested += Dispose;
            _stateMachine.ChangeSystemState(SystemStateType.PrepareSystem);
        }

        public void Dispose()
        {
            if (_shuttingDown)
                return;

            _shuttingDown = true;
            _view.ApplicationPauseChanged -= OnApplicationPauseChanged;
            _view.ShutdownRequested -= Dispose;
            try
            {
                _stateMachine.Stop();
            }
            finally
            {
                _systemScene.Shutdown();
            }
        }

        async void OnApplicationPauseChanged(bool paused)
        {
            if (_wasPaused == paused)
                return;

            _wasPaused = paused;
            if (_stateMachine.CurrentState != SystemStateType.Running)
                return;

            if (paused)
            {
                _systemScene.SaveLogicalUtcOnPause();
                return;
            }

            try
            {
                await _systemScene.RefreshOnlineTimeOnResumeAsync();
            }
            catch (OperationCanceledException) when (_shuttingDown)
            {
            }
            catch (Exception exception)
            {
                _log.Write(LogLevelType.ERROR, "Clock", nameof(SystemScenePresenter), "ResumeFailed",
                    exception: exception);
            }
        }
    }
}
