using Assets.Scripts.Common.UI.Base;

namespace Scripts.Features.CommonPopup.Components
{
    public sealed class CommonPopupText : BaseText<CommonPopupTextType> { }

    public enum CommonPopupTextType
    {
        Title = 0,
        Message = 1,
        LeftLabel = 2,
        RightLabel = 3,
        MuteLabel = 4,
        GuideDescription = 5,
    }
}
