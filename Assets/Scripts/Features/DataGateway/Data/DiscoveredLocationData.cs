namespace Scripts.Features.DataGateway.Data
{
    public sealed class DiscoveredLocationData
    {
        public string LocationId { get; }
        public long FirstDiscoveredUtcSeconds { get; }

        public DiscoveredLocationData(string locationId, long firstDiscoveredUtcSeconds)
        {
            LocationId = locationId;
            FirstDiscoveredUtcSeconds = firstDiscoveredUtcSeconds;
        }
    }
}
