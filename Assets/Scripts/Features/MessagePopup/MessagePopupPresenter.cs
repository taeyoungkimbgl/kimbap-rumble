using System;

namespace Scripts.Features.MessagePopup
{
    public sealed class MessagePopupPresenter : IDisposable
    {
        private readonly MessagePopupModel _model;
        private readonly MessagePopupView _view;

        public MessagePopupPresenter(MessagePopupModel model, MessagePopupView view)
        {
            _model = model;
            _view = view;
        }

        public void Start()
        {
            _model.Changed += Render;
            _view.LeftClicked += _model.RequestLeft;
            _view.RightClicked += _model.RequestRight;
            Render();
        }

        public void Dispose()
        {
            _model.Changed -= Render;
            _view.LeftClicked -= _model.RequestLeft;
            _view.RightClicked -= _model.RequestRight;
        }

        private void Render() => _view.Render(_model.Context, _model.LeftEnabled, _model.RightEnabled);
    }
}
