using UnityEditor;
using UnityEngine;

namespace SeaFishing
{
    internal sealed class FishingArtImporter : AssetPostprocessor
    {
        public override uint GetVersion() => 2;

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
            importer.filterMode = FilterMode.Point;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
