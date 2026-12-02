using Scripts.Common.Core.StateMachine;

namespace Scripts.Scenes.GameScene.StateMachine.Service
{
    public interface IStateMachineService
    {
        event System.Action ScreenChanging;
        event System.Action<ScreenStateType> ScreenChanged;
        event System.Action<bool> ScreenChangeFailed;
        void RegisterGameState(IState<GameStateType> state);
        void RegisterScreenState(IState<ScreenStateType> state);
        void RegisterDetectionState(IState<DetectionStateType> state);
        void ChangeGameState(GameStateType type, bool allowReentry = false);
        void ChangeScreenState(ScreenStateType type, bool allowReentry = false);
        void ChangeDetectionState(DetectionStateType type);
    }
}
