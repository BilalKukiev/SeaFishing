using System;
using UnityEditor;
using UnityEngine;

namespace SeaFishing
{
    internal static class PresentationChecks
    {
        [MenuItem("Sea Fishing/Validate Presentation")]
        internal static void Run()
        {
            foreach (var name in new[] { "GolosText-Regular", "GolosText-SemiBold", "Lora-Bold" })
            {
                var font = Resources.Load<Font>("Fonts/" + name);
                if (!font) throw new InvalidOperationException("Отсутствует шрифт " + name);
                foreach (char c in "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя0123456789")
                    if (!font.HasCharacter(c))
                        throw new InvalidOperationException($"Нет символа {c} в {name}.");
            }
            foreach (string key in new[] { "Twilight", "OpenSea", "Air", "Drift", "Glint",
                "DeckPanel", "DeckButton", "DeckCard", "Coin", "NavigationButton", "ButtonFace" })
            {
                var sprite = Resources.Load<Sprite>("Sprites/UI/" + key);
                if (!sprite || sprite.texture.mipmapCount != 1)
                    throw new InvalidOperationException("Проверьте импорт " + key);
                if ((key.StartsWith("Deck") || key == "NavigationButton" || key == "ButtonFace") &&
                    sprite.border == Vector4.zero)
                    throw new InvalidOperationException("Нет границ нарезки " + key);
                if ((key == "Twilight" || key == "OpenSea") && sprite.rect.width * 9 != sprite.rect.height * 16)
                    throw new InvalidOperationException("Фон должен иметь формат 16:9.");
            }
            foreach (string name in new[] { "Sunset", "QuietHarbor" })
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/SeaFishing/Audio/{name}.ogg");
                if (!clip || clip.length <= 10)
                    throw new InvalidOperationException($"Проверьте импорт {name}.ogg.");
                Debug.Log($"Музыка {name} — {clip.length:0.0} с.");
            }
        }
    }
}
