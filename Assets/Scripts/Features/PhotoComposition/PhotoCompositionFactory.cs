using System;
using System.IO;
using System.Linq;
using Scripts.Features.DataGateway;
using Scripts.Features.DataGateway.Data;
using UnityEngine;
using VContainer;
using Object = UnityEngine.Object;

namespace Scripts.Features.PhotoComposition
{
    public sealed class PhotoCompositionFactory
    {
        private const int Width = 1600;
        private const int Height = 1000;

        [Inject] IDataGatewayService _data;

        public Texture2D CreatePhoto(string photoVariantId)
        {
            var variant = _data.ReadPhotoVariants().Single(photo => photo.PhotoVariantId == photoVariantId);
            var equipment = _data.ReadPhotoDefaultEquipment()
                .ToDictionary(item => item.SlotType, item => _data.ReadEquipment(item.EquipmentId).PhotoImagePath);
            var layouts = _data.ReadPhotoLayerLayouts(photoVariantId).ToDictionary(layout => layout.LayerType);
            var layers = new[] { "character", "weapon", "shield", "accessory" }
                .Select(type => layouts[type]).OrderBy(layout => layout.SortingOrder);

            var background = ReadTexture(variant.BackgroundImagePath);
            try
            {
                if (background.width != Width || background.height != Height)
                    throw new InvalidDataException($"Unexpected Rumble background size: {variant.BackgroundImagePath}");

                var pixels = background.GetPixels32();
                foreach (var layout in layers)
                {
                    var path = layout.LayerType == "character"
                        ? variant.CharacterImagePath
                        : equipment[layout.LayerType];
                    var layer = ReadTexture(path);
                    try
                    {
                        BlendLayer(pixels, layer, layout);
                    }
                    finally
                    {
                        Object.Destroy(layer);
                    }
                }

                background.SetPixels32(pixels);
                background.Apply(updateMipmaps: false, makeNoLongerReadable: true);
                return background;
            }
            catch
            {
                Object.Destroy(background);
                throw;
            }
        }

        private Texture2D ReadTexture(string path)
        {
            var bytes = _data.ReadImageBytes(path);
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
            try
            {
                if (!texture.LoadImage(bytes))
                    throw new InvalidDataException($"Could not decode Rumble image: {path}");
                return texture;
            }
            catch
            {
                Object.Destroy(texture);
                throw;
            }
        }

        private static void BlendLayer(Color32[] background, Texture2D layer, PhotoLayerLayoutData layout)
        {
            if (layout.RotationDegrees != 0 || layout.ScaleX <= 0 || layout.ScaleY <= 0)
                throw new InvalidDataException($"Invalid Rumble photo layer transform: {layout.LayerType}");

            // The master uses top-left coordinates. Unity stores pixel rows from the bottom.
            var left = Math.Max(0, (int)Math.Ceiling(layout.PositionX - 0.5));
            var top = Math.Max(0, (int)Math.Ceiling(layout.PositionY - 0.5));
            var right = Math.Min(Width, (int)Math.Ceiling(layout.PositionX + layer.width * layout.ScaleX - 0.5));
            var bottom = Math.Min(Height, (int)Math.Ceiling(layout.PositionY + layer.height * layout.ScaleY - 0.5));
            var source = layer.GetPixels32();

            for (var y = top; y < bottom; y++)
            {
                var layerY = (int)((y + 0.5 - layout.PositionY) / layout.ScaleY);
                var sourceRow = (layer.height - 1 - layerY) * layer.width;
                var targetRow = (Height - 1 - y) * Width;
                for (var x = left; x < right; x++)
                {
                    var layerX = (int)((x + 0.5 - layout.PositionX) / layout.ScaleX);
                    var foreground = source[sourceRow + layerX];
                    if (foreground.a == 0)
                        continue;

                    var index = targetRow + x;
                    var behind = background[index];
                    var alpha = foreground.a;
                    var inverseAlpha = 255 - alpha;
                    background[index] = new Color32(
                        (byte)((foreground.r * alpha + behind.r * inverseAlpha + 127) / 255),
                        (byte)((foreground.g * alpha + behind.g * inverseAlpha + 127) / 255),
                        (byte)((foreground.b * alpha + behind.b * inverseAlpha + 127) / 255),
                        255);
                }
            }
        }
    }
}
