using System;
using VContainer;

namespace Scripts.Features.MessagePopup
{
    internal sealed class MessagePopupInstaller : IDisposable
    {
        readonly MessagePopupModel _model;
        readonly MessagePopupPresenter _presenter;

        public IMessagePopupService Service { get; }

        public MessagePopupInstaller(MessagePopupView view)
        {
            _model = new MessagePopupModel();
            _presenter = new MessagePopupPresenter(_model, view);
            Service = new MessagePopupServiceImpl(_model);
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
