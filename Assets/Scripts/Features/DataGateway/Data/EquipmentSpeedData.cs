namespace Scripts.Features.DataGateway.Data
{
    public sealed class EquipmentSpeedData
    {
        public string EquipmentId { get; }
        public double ReductionRatio { get; }

        public EquipmentSpeedData(string equipmentId, double reductionRatio)
        {
            EquipmentId = equipmentId;
            ReductionRatio = reductionRatio;
        }
    }
}
