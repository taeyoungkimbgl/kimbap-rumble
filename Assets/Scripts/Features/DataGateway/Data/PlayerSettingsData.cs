namespace Scripts.Features.DataGateway.Data
{
    public sealed class PlayerSettingsData
    {
        public bool Mute { get; }
        public bool GuideCompleted { get; }
        public string WindowMode { get; }
        public int WindowWidth { get; }
        public int WindowHeight { get; }

        public PlayerSettingsData(bool mute, bool guideCompleted, string windowMode, int windowWidth, int windowHeight)
        {
            Mute = mute;
            GuideCompleted = guideCompleted;
            WindowMode = windowMode;
            WindowWidth = windowWidth;
            WindowHeight = windowHeight;
        }
    }
}
