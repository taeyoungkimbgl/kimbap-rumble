namespace Scripts.Features.DataGateway.Data
{
    public sealed class PhotoDefaultEquipmentData
    {
        public string SlotType { get; }
        public string EquipmentId { get; }

        public PhotoDefaultEquipmentData(string slotType, string equipmentId)
        {
            SlotType = slotType;
            EquipmentId = equipmentId;
        }
    }
}
