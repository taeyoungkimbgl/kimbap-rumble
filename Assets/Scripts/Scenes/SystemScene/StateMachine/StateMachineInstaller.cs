using Scripts.Scenes.SystemScene.StateMachine.Service;
using Scripts.Scenes.SystemScene.StateMachine.Service.Impl;
using Scripts.Scenes.SystemScene.StateMachine.SystemState;
using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.SystemScene.StateMachine
{
    internal static class StateMachineInstaller
    {
        public static void Register(IContainerBuilder builder)
        {
            builder.Register<IStateMachineService, StateMachineServiceImpl>(Lifetime.Singleton);
            builder.Register<StateMachineModel>(Lifetime.Singleton);
            builder.RegisterEntryPoint<StateMachinePresenter>();
            builder.RegisterEntryPoint<StateMachineUpdater>();

            builder.Register<PrepareSystem>(Lifetime.Singleton);
            builder.Register<LoadGameScene>(Lifetime.Singleton);
            builder.Register<Running>(Lifetime.Singleton);
            builder.Register<StartupFailed>(Lifetime.Singleton);
        }
    }
}
