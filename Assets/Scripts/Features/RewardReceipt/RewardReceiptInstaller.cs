using VContainer;

namespace Scripts.Features.RewardReceipt
{
    public static class RewardReceiptInstaller
    {
        public static void Register(IContainerBuilder builder)
        {
            builder.Register<IRewardReceiptService, RewardReceiptServiceImpl>(Lifetime.Singleton);
        }
    }
}
