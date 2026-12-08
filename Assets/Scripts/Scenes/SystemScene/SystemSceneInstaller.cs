using System;
using System.Threading;
using Scripts.Common.Core.RestApi;
using Scripts.Common.Features.Config;
using Scripts.Common.Log;
using Scripts.Features.DataGateway;
using Scripts.Features.Localization;
using Scripts.Features.CommonPopup;
using Scripts.Features.OnlineTime;
using Scripts.Scenes.SystemScene.StateMachine;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.SystemScene
{
    public class SystemSceneInstaller : LifetimeScope
    {
        [SerializeField] SystemSceneView _view;
        [SerializeField] CommonPopupView _commonPopupView;
        [SerializeField] ConfigView _configView;
        [SerializeField] RestApiView _restApiView;
        [SerializeField] Scripts.Common.Log.LogConfig _logConfig = new();

        CommonPopupInstaller _commonPopup;

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(gameObject);
            _commonPopup = new CommonPopupInstaller(_commonPopupView);
            _view.InitializeStartupFailure(_commonPopup.Service, QuitStartup);
            BuildSharedScope();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register(_ => new CancellationTokenSource(), Lifetime.Singleton);
            builder.Register<ISystemSceneService, SystemSceneServiceImpl>(Lifetime.Singleton);
            OnlineTimeInstaller.Register(builder);

            _commonPopup.Register(builder);
            LogInstaller.Register(builder, _logConfig);
            ConfigInstaller.Register(builder, _configView, _view.ShowStartupFailure);
            LocalizationInstaller.Register(builder, QuitStartup);
            DataGatewayInstaller.Register(builder, QuitStartup);
            RestApiInstaller.Register(builder, _restApiView);

            StateMachineInstaller.Register(builder);
            builder.RegisterComponent(_view);
            builder.Register<SystemSceneModel>(Lifetime.Singleton);
            builder.RegisterEntryPoint<SystemScenePresenter>();
        }

        protected override void OnDestroy()
        {
            try
            {
                _view.RequestShutdown();
            }
            finally
            {
                try
                {
                    _commonPopup?.Dispose();
                }
                finally
                {
                    base.OnDestroy();
                }
            }
        }

        void BuildSharedScope()
        {
            try
            {
                if (Container != null)
                    DisposeCore();
                Build();
            }
            catch (Exception exception)
            {
                try
                {
                    DisposeCore();
                }
                catch (Exception cleanupException)
                {
                    Debug.LogError($"SystemScene startup cleanup failed (SharedScope): {cleanupException}", this);
                }

                Debug.LogError($"SystemScene startup failed (SharedScope): {exception}", this);
                _view.ShowStartupFailure();
            }
        }

        void QuitStartup()
        {
            try
            {
                try
                {
                    _view.RequestShutdown();
                }
                finally
                {
                    DisposeCore();
                }
            }
            finally
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }
    }
}
