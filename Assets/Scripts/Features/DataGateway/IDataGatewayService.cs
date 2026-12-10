using System;
using System.Collections.Generic;
using Scripts.Features.DataGateway.Data;

namespace Scripts.Features.DataGateway
{
    public interface IDataGatewayService : IDisposable
    {
        event Action EquippedItemsChanged;
        event Action RumbleChanged;

        bool IsInitialized { get; }
        void Initialize(string streamingAssetsPath, string persistentDataPath);

        MasterMetadataData ReadMasterMetadata();
        IReadOnlyList<EquipmentData> ReadEquipment();
        EquipmentData ReadEquipment(string equipmentId);
        IReadOnlyList<LocationData> ReadLocations();
        LocationData ReadLocation(string locationId);
        IReadOnlyList<PhotoVariantData> ReadPhotoVariants();
        IReadOnlyList<PhotoVariantData> ReadPhotoVariants(string locationId);
        IReadOnlyList<PhotoLayerLayoutData> ReadPhotoLayerLayouts();
        IReadOnlyList<PhotoLayerLayoutData> ReadPhotoLayerLayouts(string photoVariantId);
        IReadOnlyList<PhotoDefaultEquipmentData> ReadPhotoDefaultEquipment();
        IReadOnlyList<EquipmentSpeedData> ReadEquipmentSpeed();

        SaveMetadataData ReadSaveMetadata();
        PlayerSettingsData ReadPlayerSettings();
        IReadOnlyList<OwnedEquipmentData> ReadOwnedEquipment();
        IReadOnlyList<EquippedItemData> ReadEquippedItems();
        ActiveRumbleData ReadActiveRumble();
        IReadOnlyList<AlbumPhotoData> ReadAlbumPhotos();
        IReadOnlyList<DiscoveredLocationData> ReadDiscoveredLocations();

        void SaveMute(bool mute);
        void SaveEquippedItem(EquippedItemData item, long? logicalUtcSeconds);
        void SaveActiveRumble(ActiveRumbleData rumble, long logicalUtcSeconds);
        bool ShortenRumbleCompletion(Guid rumbleId, long completesUtcSeconds);
        ActiveRumbleData SaveRumbleResult(RumbleResultSaveData result);
        void SaveLogicalUtc(long logicalUtcSeconds, long updatedUtcSeconds);

        byte[] ReadImageBytes(string relativePath);
    }
}
