namespace Scripts.Features.Localization
{
    public interface ILocalizationService
    {
        bool IsInitialized { get; }
        void Initialize(string streamingAssetsPath);
        string GetText(string key);
    }
}
