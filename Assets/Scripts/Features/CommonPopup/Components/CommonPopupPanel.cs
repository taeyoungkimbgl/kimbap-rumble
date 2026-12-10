using Assets.Scripts.Common.UI.Base;

namespace Scripts.Features.CommonPopup.Components
{
    public sealed class CommonPopupPanel : BasePanel<CommonPopupPanelType> { }

    public enum CommonPopupPanelType
    {
        Message = 0,
        Settings = 1,
        FirstTimeGuide = 2,
    }
}
