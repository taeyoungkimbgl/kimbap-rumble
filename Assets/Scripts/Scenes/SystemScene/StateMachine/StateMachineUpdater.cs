using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.SystemScene.StateMachine
{
    internal sealed class StateMachineUpdater : ITickable
    {
        [Inject] StateMachineModel _model;

        public void Tick()
        {
            _model.CurrentSystemState?.Update();
        }
    }
}
