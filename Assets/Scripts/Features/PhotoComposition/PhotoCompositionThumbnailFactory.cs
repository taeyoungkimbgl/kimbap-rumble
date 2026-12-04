using UnityEngine;

namespace Scripts.Features.PhotoComposition
{
    public sealed class PhotoCompositionThumbnailFactory
    {
        public const int Width = 576;
        public const int Height = 360;

        public byte[] CreatePng(Texture source)
        {
            var previousTarget = RenderTexture.active;
            var previousSrgbWrite = GL.sRGBWrite;
            var target = RenderTexture.GetTemporary(Width, Height, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                var texture = new Texture2D(Width, Height, TextureFormat.RGB24, mipChain: false);
                try
                {
                    GL.sRGBWrite = QualitySettings.activeColorSpace == ColorSpace.Linear;
                    Graphics.Blit(source, target);
                    RenderTexture.active = target;
                    texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0, recalculateMipMaps: false);
                    return texture.EncodeToPNG();
                }
                finally
                {
                    Object.Destroy(texture);
                }
            }
            finally
            {
                RenderTexture.active = previousTarget;
                GL.sRGBWrite = previousSrgbWrite;
                RenderTexture.ReleaseTemporary(target);
            }
        }
    }
}
