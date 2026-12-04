using System.IO;
using System.Linq;
using UnityEngine;

namespace Scripts.Features.PhotoComposition.Modules
{
    public sealed class ThumbnailReader
    {
        private static readonly byte[] PngSignature = { 137, 80, 78, 71, 13, 10, 26, 10 };

        public bool Exists(string path) => File.Exists(path);

        public Texture2D Read(string path)
        {
            var bytes = File.ReadAllBytes(path);
            var texture = new Texture2D(2, 2, TextureFormat.RGB24, mipChain: false);
            try
            {
                if (!bytes.Take(PngSignature.Length).SequenceEqual(PngSignature)
                    || !texture.LoadImage(bytes, markNonReadable: true)
                    || texture.width != PhotoCompositionThumbnailFactory.Width
                    || texture.height != PhotoCompositionThumbnailFactory.Height)
                {
                    File.Delete(path);
                    throw new InvalidDataException($"Invalid Rumble thumbnail: {path}");
                }

                return texture;
            }
            catch
            {
                Object.Destroy(texture);
                throw;
            }
        }
    }
}
