using UnityEngine;

namespace Scripts.Features.PhotoComposition
{
    public interface IPhotoCompositionService
    {
        Texture2D AcquirePhoto(string photoVariantId);
        void ReleasePhoto(string photoVariantId);
        void EnsureThumbnail(string photoVariantId, Texture source);
        Texture2D AcquireThumbnail(string photoVariantId);
        void ReleaseThumbnail(string photoVariantId);
        void PrepareOwnedThumbnails();
    }
}
