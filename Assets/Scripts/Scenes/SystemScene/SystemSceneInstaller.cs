using System;
using Scripts.Common.Core.RestApi;
using Scripts.Common.Features.Config;
using Scripts.Common.Log;
using Scripts.Features.DataGateway;
using Scripts.Features.Localization;
using Scripts.Features.MessagePopup;
using Scripts.Scenes.SystemScene.Modules;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Scripts.Scenes.SystemScene
{
    public class SystemSceneInstaller : LifetimeScope
    {
        [SerializeField] SystemSceneView _view;
        [SerializeField] MessagePopupView _messagePopupView;
        [SerializeField] ConfigView _configView;
        [SerializeField] RestApiView _restApiView;
        [SerializeField] Scripts.Common.Log.LogConfig _logConfig = new();

        MessagePopupInstaller _messagePopup;
        SystemScenePresenter _presenter;

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(gameObject);
            _messagePopup = new MessagePopupInstaller(_messagePopupView);
            _view.InitializeStartupFailure(_messagePopup.Service, RetryStartup, QuitStartup);
            BuildSharedScope();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<SystemSceneServiceImpl>(Lifetime.Singleton).As<ISystemSceneService>().AsSelf();
            builder.Register<NtpTimeReader>(Lifetime.Singleton);
            builder.Register<LocalizationServiceImpl>(Lifetime.Singleton).As<ILocalizationService>().AsSelf();

            _messagePopup.Register(builder);
            LogInstaller.Register(builder, _logConfig);
            ConfigInstaller.Register(builder, _configView);
            DataGatewayInstaller.Register(builder);
            RestApiInstaller.Register(builder, _restApiView);

            builder.RegisterComponent(_view);
            builder.Register<SystemSceneModel>(Lifetime.Singleton);
            builder.RegisterEntryPoint<SystemScenePresenter>().AsSelf();
        }

        protected override void OnDestroy()
        {
            _messagePopup.Dispose();
            base.OnDestroy();
        }

        void BuildSharedScope()
        {
            try
            {
                if (Container != null)
                    DisposeCore();
                Build();
                _presenter = Container.Resolve<SystemScenePresenter>();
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
                _view.ShowStartupFailure(SystemSceneView.StartupFailed);
            }
        }

        void RetryStartup()
        {
            if (_presenter == null)
                BuildSharedScope();
            else
                _presenter.RetryStartup();
        }

        void QuitStartup()
        {
            try
            {
                if (_presenter == null)
                    DisposeCore();
                else
                    _presenter.Dispose();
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
