using System.Linq;
using Scripts.Common.Core.StateMachine;
using Scripts.Common.Log;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Scripts.Scenes.GameScene.StateMachine.Service.Impl
{
    public class StateMachineServiceImpl : IStateMachineService
    {
        [Inject] StateMachineModel _model;
        [Inject] ILogService _log;

        public event System.Action ScreenChanging
        {
            add => _model.ScreenChanging += value;
            remove => _model.ScreenChanging -= value;
        }

        public event System.Action<ScreenStateType> ScreenChanged
        {
            add => _model.ScreenChanged += value;
            remove => _model.ScreenChanged -= value;
        }

        public event System.Action<bool> ScreenChangeFailed
        {
            add => _model.ScreenChangeFailed += value;
            remove => _model.ScreenChangeFailed -= value;
        }

        public void RegisterGameState(IState<GameStateType> state)
        {
            if (_model.GameStates.Any(x => x.StateId == state.StateId))
            {
                return;
            }

            _model.GameStates.Add(state);
        }

        public void RegisterScreenState(IState<ScreenStateType> state)
        {
            if (_model.ScreenStates.Any(x => x.StateId == state.StateId))
            {
                return;
            }

            _model.ScreenStates.Add(state);
        }

        public void RegisterDetectionState(IState<DetectionStateType> state)
        {
            if (_model.DetectionStates.Any(x => x.StateId == state.StateId))
            {
                return;
            }

            _model.DetectionStates.Add(state);
        }

        public void ChangeGameState(GameStateType type, bool allowReentry = false)
        {
            if (_model.CurrentGameState != null
                && _model.CurrentGameState.StateId == type
                && !allowReentry)
            {
                return;
            }

            var nextState = _model.GameStates.FirstOrDefault(x => x.StateId == type);
            if (nextState == null)
            {
                Debug.LogError($"GameScene game state is not registered. state={type}");
                return;
            }

            _model.CurrentGameState?.Exit();
            _model.CurrentGameState = nextState;
            _model.CurrentGameState.Enter();
            _log.Write(LogLevelType.DEBUG, "State", "StateMachineServiceImpl.ChangeGameState",
                "Entered", $"State={type}");
        }

        public void ChangeScreenState(ScreenStateType type, bool allowReentry = false)
        {
            if (_model.CurrentScreenState != null
                && _model.CurrentScreenState.StateId == type
                && !allowReentry)
            {
                return;
            }

            var nextState = _model.ScreenStates.FirstOrDefault(x => x.StateId == type);
            if (nextState == null)
            {
                Debug.LogError($"GameScene screen state is not registered. state={type}");
                return;
            }

            var operation = _log.BeginOperation("UI", "StateMachineServiceImpl.ChangeScreenState",
                "ScreenChange", "GameScene", new Dictionary<string, object>
                {
                    ["From"] = _model.CurrentScreenState?.StateId.ToString() ?? "None",
                    ["To"] = type.ToString()
                });
            var exitStarted = false;
            try
            {
                _model.NotifyScreenChanging();
                exitStarted = true;
                var previousState = _model.CurrentScreenState;
                _model.CurrentScreenState = null;
                previousState?.Exit();
                _model.CurrentScreenState = nextState;
                nextState.Enter();
            }
            catch (System.Exception exception)
            {
                if (exitStarted)
                    ExitIncompleteScreen();

                operation.Complete("Failed", LogLevelType.ERROR, exception);
                _model.NotifyScreenChangeFailed(previousScreenKept: !exitStarted);
                throw;
            }

            _model.NotifyScreenChanged(type);
            operation.Complete();
        }

        private void ExitIncompleteScreen()
        {
            var incompleteState = _model.CurrentScreenState;
            _model.CurrentScreenState = null;
            try
            {
                incompleteState?.Exit();
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        public void ChangeDetectionState(DetectionStateType type)
        {
            if (_model.CurrentDetectionState != null
                && _model.CurrentDetectionState.StateId == type)
            {
                return;
            }

            var nextState = _model.DetectionStates.FirstOrDefault(x => x.StateId == type);
            if (nextState == null)
            {
                Debug.LogError($"GameScene detection state is not registered. state={type}");
                return;
            }

            _model.CurrentDetectionState?.Exit();
            _model.CurrentDetectionState = nextState;
            _model.CurrentDetectionState.Enter();
            _log.Write(LogLevelType.DEBUG, "State", "StateMachineServiceImpl.ChangeDetectionState",
                "Entered", $"State={type}");
        }
    }
}
