using System.Collections.Generic;
using UnityEngine;

namespace SeaFishing
{
    internal static class SpriteAssets
    {
        private static readonly Dictionary<string, Sprite> converted = new();

        internal static Sprite Load(string path)
        {
            if (converted.TryGetValue(path, out var cached) && cached != null)
                return cached;

            var sprite = Resources.Load<Sprite>(path);
            if (sprite != null) return sprite;

            // Older imports can expose only Texture2D until Unity rebuilds its cache.
            var texture = Resources.Load<Texture2D>(path);
            if (texture == null) return null;

            var border = path switch
            {
                "Sprites/UI/NavigationButton" or "Sprites/UI/ButtonFace" => new Vector4(32, 24, 32, 24),
                "Sprites/UI/DeckButton" or "Sprites/UI/DeckPanel" or "Sprites/UI/DeckCard" => new Vector4(26,28,26,26),
                "Sprites/UI/LagoonPanel" or "Sprites/UI/Inlet" or "Sprites/UI/TideFrame" => Vector4.one * 10f,
                _ => Vector4.zero
            };
            sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                Vector2.one * .5f, 100f, 0, SpriteMeshType.FullRect, border);
            converted[path] = sprite;
            return sprite;
        }
    }
}
