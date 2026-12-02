namespace Scripts.Features.Footer
{
    public interface IFooterService
    {
        void Apply(FooterContext context);
        void BeginScreenChange();
        void CompleteScreenChange();
        void DiscardScreen();
        void SetModalBlocked(bool blocked);
    }
}
