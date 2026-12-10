using Assets.Scripts.Common.UI.Base;
using UnityEngine;

namespace Scripts.Features.CommonPopup.Components
{
    public sealed class CommonPopupImage : BaseImage<CommonPopupImageType>
    {
        internal void SetGuideSprite(Sprite sprite)
        {
            SetSprite(sprite);
            TargetImage.enabled = sprite != null;
        }
    }

    public enum CommonPopupImageType
    {
        MuteState = 0,
        Guide = 1,
    }
}
