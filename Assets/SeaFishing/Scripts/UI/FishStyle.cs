using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    internal static class FishStyle
    {
        internal static (string title, Color32 color, int rank) Of(FishSpecies fish) => fish.rarity switch
        {
            "legendary" => ("Легендарная", new Color32(255, 204, 95, 255), 4),
            "epic" => ("Эпическая", new Color32(210, 164, 249, 255), 3),
            "rare" => ("Редкая", new Color32(111, 202, 255, 255), 2),
            "uncommon" => ("Необычная", new Color32(110, 221, 157, 255), 1),
            _ => ("Обычная", new Color32(201, 218, 228, 255), 0)
        };

        internal static Image Band(RectTransform parent, string name, Vector2 anchor, Vector2 size, Vector2 position)
        {
            var existing = parent.Find(name);
            if (existing != null) return existing.GetComponent<Image>();
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.raycastTarget = false;
            var rect = image.rectTransform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return image;
        }
    }
}
