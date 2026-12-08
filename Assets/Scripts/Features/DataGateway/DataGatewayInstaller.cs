using System;
using VContainer;
using VContainer.Unity;
using Scripts.Features.DataGateway.Modules.Reader;
using Scripts.Features.DataGateway.Modules.Writer;

namespace Scripts.Features.DataGateway
{
    public static class DataGatewayInstaller
    {
        public static void Register(IContainerBuilder builder, Action quitStartup)
        {
            builder.Register<IDataGatewayService, DataGatewayServiceImpl>(Lifetime.Singleton);
            builder.Register<DataGatewayModel>(Lifetime.Singleton);
            builder.Register<DataGatewayView>(Lifetime.Singleton);
            builder.RegisterEntryPoint<DataGatewayPresenter>()
                .WithParameter(nameof(quitStartup), quitStartup);
            builder.Register<DataGatewaySqlReader>(Lifetime.Singleton);
            builder.Register<DataGatewayReader>(Lifetime.Singleton);
            builder.Register<DataGatewayWriter>(Lifetime.Singleton);
            builder.Register<DataGatewaySaveWriter>(Lifetime.Singleton);

            builder.Register<MasterMetadataReader>(Lifetime.Singleton);
            builder.Register<EquipmentReader>(Lifetime.Singleton);
            builder.Register<LocationReader>(Lifetime.Singleton);
            builder.Register<PhotoVariantReader>(Lifetime.Singleton);
            builder.Register<PhotoLayerLayoutReader>(Lifetime.Singleton);
            builder.Register<PhotoDefaultEquipmentReader>(Lifetime.Singleton);
            builder.Register<EquipmentSpeedReader>(Lifetime.Singleton);
            builder.Register<SaveMetadataReader>(Lifetime.Singleton);
            builder.Register<PlayerSettingsReader>(Lifetime.Singleton);
            builder.Register<OwnedEquipmentReader>(Lifetime.Singleton);
            builder.Register<EquippedItemReader>(Lifetime.Singleton);
            builder.Register<ActiveRumbleReader>(Lifetime.Singleton);
            builder.Register<AlbumPhotoReader>(Lifetime.Singleton);
            builder.Register<DiscoveredLocationReader>(Lifetime.Singleton);

            builder.Register<SaveMetadataWriter>(Lifetime.Singleton);
            builder.Register<OwnedEquipmentWriter>(Lifetime.Singleton);
            builder.Register<EquippedItemWriter>(Lifetime.Singleton);
            builder.Register<ActiveRumbleWriter>(Lifetime.Singleton);
            builder.Register<AlbumPhotoWriter>(Lifetime.Singleton);
            builder.Register<DiscoveredLocationWriter>(Lifetime.Singleton);
        }
    }
}
