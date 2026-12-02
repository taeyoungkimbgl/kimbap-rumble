using VContainer;

namespace Scripts.Features.Footer
{
    public sealed class FooterServiceImpl : IFooterService
    {
        [Inject] FooterModel _model;
        public void Apply(FooterContext context) => _model.Apply(context);
        public void BeginScreenChange() => _model.BeginScreenChange();
        public void CompleteScreenChange() => _model.CompleteScreenChange();
        public void DiscardScreen() => _model.DiscardScreen();
        public void SetModalBlocked(bool blocked) => _model.SetModalBlocked(blocked);
    }
}
