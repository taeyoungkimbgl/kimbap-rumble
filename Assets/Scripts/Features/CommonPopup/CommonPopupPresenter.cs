using System;

namespace Scripts.Features.CommonPopup
{
    public sealed class CommonPopupPresenter : IDisposable
    {
        private readonly CommonPopupModel _model;
        private readonly CommonPopupView _view;

        public CommonPopupPresenter(CommonPopupModel model, CommonPopupView view)
        {
            _model = model;
            _view = view;
        }

        public void Start()
        {
            _model.Changed += Render;
            _view.LeftClicked += _model.RequestLeft;
            _view.RightClicked += _model.RequestRight;
            _view.MuteClicked += _model.RequestMute;
            Render();
        }

        public void Dispose()
        {
            _model.Changed -= Render;
            _view.LeftClicked -= _model.RequestLeft;
            _view.RightClicked -= _model.RequestRight;
            _view.MuteClicked -= _model.RequestMute;
        }

        private void Render() => _view.Render(_model.Context, _model.LeftEnabled, _model.RightEnabled);
    }
}
