namespace Scripts.Features.Rumble.Modules
{
    internal static class RumbleCalculator
    {
        public static int CalculateDurationSeconds(int baseMinutes, int quickEquipmentCount)
        {
            var durationPercent = 100 - 5 * quickEquipmentCount;
            return (baseMinutes * 60 * durationPercent + 99) / 100;
        }

        public static long CalculateCompletionUtc(long startedUtcSeconds, long durationSeconds)
        {
            return startedUtcSeconds + durationSeconds;
        }
    }
}
