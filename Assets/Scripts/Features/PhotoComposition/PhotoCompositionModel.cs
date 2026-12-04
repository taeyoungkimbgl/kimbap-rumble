using System.Collections.Generic;
using UnityEngine;

namespace Scripts.Features.PhotoComposition
{
    public sealed class PhotoCompositionModel
    {
        // The initialized master content version is fixed for the lifetime of the GameScene.
        internal Dictionary<string, (Texture2D Texture, int References)> Photos { get; } = new();
        internal Dictionary<string, (Texture2D Texture, int References)> Thumbnails { get; } = new();
        internal string ThumbnailDirectory { get; set; }
    }
}
