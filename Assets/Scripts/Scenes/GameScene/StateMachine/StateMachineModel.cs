using System;
using System.Collections.Generic;
using Scripts.Common.Core.StateMachine;
using Scripts.Constants;

namespace Scripts.Scenes.GameScene.StateMachine
{
    public class StateMachineModel
    {
        public event Action ScreenChanging;
        public event Action<ScreenStateType> ScreenChanged;
        public event Action<bool> ScreenChangeFailed;

        public void NotifyScreenChanging() => ScreenChanging?.Invoke();
        public void NotifyScreenChanged(ScreenStateType type) => ScreenChanged?.Invoke(type);
        public void NotifyScreenChangeFailed(bool previousScreenKept) => ScreenChangeFailed?.Invoke(previousScreenKept);

        public List<IState<GameStateType>> GameStates { get; set; } = new();
        public List<IState<ScreenStateType>> ScreenStates { get; set; } = new();
        public List<IState<DetectionStateType>> DetectionStates { get; set; } = new();
        public IState<GameStateType> CurrentGameState { get; set; }
        public IState<ScreenStateType> CurrentScreenState { get; set; }
        public IState<DetectionStateType> CurrentDetectionState { get; set; }
        public EquipmentType InventoryCategory { get; set; }
        public int AlbumPage { get; set; } = 1;
        public long PhotoDetailId { get; set; }
        public ScreenStateType PhotoDetailReturnScreen { get; set; }
        public bool ResumeResult { get; set; }
        public (Guid RumbleId, long ConfirmedUtcSeconds)? VerifiedRumble { get; set; }
    }

    public enum GameStateType
    {
        PrepareSystem,
        Idle,
        ScreenOpen,
        Result,
    }

    public enum ScreenStateType
    {
        Home,
        Inventory,
        Album,
        PhotoDetail,
        Result,
    }
    public enum DetectionStateType
    {
        DetectionStandby,
        StandbyQRCode,
        DetectingQRCode,
        DetectedQRCode,
    }
}
