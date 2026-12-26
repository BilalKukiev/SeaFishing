using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SeaFishing
{
    internal sealed class FishingArtImporter : AssetPostprocessor
    {
        public override uint GetVersion() => 5;

        private void OnPostprocessTexture(Texture2D texture)
        {
            const string folder = "Assets/SeaFishing/Resources/Sprites/Environment/";
            if (assetPath != folder + "Net.png" &&
                !assetPath.StartsWith(folder + "Cabin0", System.StringComparison.Ordinal))
                return;

            int width = texture.width;
            int height = texture.height;
            var pixels = texture.GetPixels32();
            var pending = new Queue<int>();

            // Only follow pale matte connected to the outside or a transparent mesh opening.
            // Enclosed highlights in the windows and floats must remain opaque.
            bool IsMatte(Color32 c)
            {
                int min = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
                int max = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
                return c.a != 0 && min >= 160 && max - min <= 45;
            }

            void Clear(int i)
            {
                pixels[i].a = 0;
                pending.Enqueue(i);
            }

            for (int i = 0; i < pixels.Length; i++)
            {
                if (!IsMatte(pixels[i])) continue;
                int x = i % width;
                int y = i / width;
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                {
                    Clear(i);
                    continue;
                }
                for (int row = i - width; row <= i + width; row += width)
                {
                    if (pixels[row - 1].a != 0 && pixels[row].a != 0 && pixels[row + 1].a != 0)
                        continue;
                    Clear(i);
                    break;
                }
            }

            if (pending.Count == 0) return;
            while (pending.Count > 0)
            {
                int i = pending.Dequeue();
                int x = i % width;
                int y = i / width;
                for (int ny = Mathf.Max(0, y - 1); ny <= Mathf.Min(height - 1, y + 1); ny++)
                for (int nx = Mathf.Max(0, x - 1); nx <= Mathf.Min(width - 1, x + 1); nx++)
                {
                    int index = ny * width + nx;
                    if (IsMatte(pixels[index])) Clear(index);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
        }

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/SeaFishing/Resources/Sprites/", System.StringComparison.Ordinal))
                return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            if (assetPath.EndsWith("/ButtonFace.png") || assetPath.EndsWith("/NavigationButton.png"))
                importer.spriteBorder = new Vector4(32, 24, 32, 24);
            if (assetPath.EndsWith("/MenuFrame.png"))
                importer.spriteBorder = new Vector4(32, 28, 32, 100);
            if (assetPath.EndsWith("/LagoonPanel.png") || assetPath.EndsWith("/Inlet.png") || assetPath.EndsWith("/TideFrame.png"))
                importer.spriteBorder = new Vector4(10, 10, 10, 10);
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            bool deck = assetPath.Contains("/UI/Deck");
            if (deck) importer.spriteBorder = new Vector4(26, 28, 26, 26);
            bool smooth = deck || assetPath.EndsWith("Twilight.png") || assetPath.EndsWith("OpenSea.png") ||
                assetPath.EndsWith("Drift.png") || assetPath.EndsWith("Glint.png") || assetPath.EndsWith("Air.png");
            importer.filterMode = smooth ? FilterMode.Bilinear : FilterMode.Point;
            importer.maxTextureSize = 2048;
            importer.spritePixelsPerUnit = 100;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
