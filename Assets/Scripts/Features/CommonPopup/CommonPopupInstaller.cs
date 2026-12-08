using System;
using VContainer;

namespace Scripts.Features.CommonPopup
{
    internal sealed class CommonPopupInstaller : IDisposable
    {
        readonly CommonPopupModel _model;
        readonly CommonPopupPresenter _presenter;

        public ICommonPopupService Service { get; }

        public CommonPopupInstaller(CommonPopupView view)
        {
            _model = new CommonPopupModel();
            _presenter = new CommonPopupPresenter(_model, view);
            Service = new CommonPopupServiceImpl(_model);
            _presenter.Start();
        }

        public void Register(IContainerBuilder builder) => builder.RegisterInstance(Service);

        public void Dispose()
        {
            _presenter.Dispose();
            _model.Dispose();
        }
    }
}
