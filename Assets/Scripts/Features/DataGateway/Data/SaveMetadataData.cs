namespace Scripts.Features.DataGateway.Data
{
    public sealed class SaveMetadataData
    {
        public int SchemaVersion { get; }
        public int BaseContentVersion { get; }
        public string ClockSource { get; }
        public long CreatedUtcSeconds { get; }
        public long UpdatedUtcSeconds { get; }
        public long LogicalUtcSeconds { get; }

        public SaveMetadataData(
            int schemaVersion,
            int baseContentVersion,
            string clockSource,
            long createdUtcSeconds,
            long updatedUtcSeconds,
            long logicalUtcSeconds)
        {
            SchemaVersion = schemaVersion;
            BaseContentVersion = baseContentVersion;
            ClockSource = clockSource;
            CreatedUtcSeconds = createdUtcSeconds;
            UpdatedUtcSeconds = updatedUtcSeconds;
            LogicalUtcSeconds = logicalUtcSeconds;
        }
    }
}
