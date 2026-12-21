using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    internal static class CoinBalance
    {
        // Reserve a trailing square only for labels that currently show currency.
        internal static void Set(Text label, string text, bool money = true)
        {
            RectTransform rect = label.rectTransform;
            var coin = rect.Find("Coin") as RectTransform;
            if (coin == null && money)
            {
                var image = new GameObject("Coin", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                image.sprite = SpriteAssets.Load("Sprites/UI/Coin");
                image.raycastTarget = false;
                image.preserveAspect = true;
                coin = image.rectTransform;
                coin.SetParent(rect, false);
                coin.gameObject.SetActive(false);
            }
            label.alignment = TextAnchor.MiddleCenter;
            label.text = text;
            if (coin == null) return;
            if (coin.gameObject.activeSelf != money)
            {
                float reserve = label.fontSize + 10;
                rect.offsetMax += Vector2.right * (money ? -reserve : reserve);
                coin.gameObject.SetActive(money);
            }
            if (!money) return;
            label.resizeTextForBestFit = true;
            label.resizeTextMaxSize = label.fontSize;
            float available = rect.rect.width;
            float scale = Mathf.Min(1f, available / Mathf.Max(1f, label.preferredWidth));
            coin.sizeDelta = Vector2.one * (label.fontSize * scale);
            coin.anchoredPosition = Vector2.right * (Mathf.Min(label.preferredWidth, available) / 2 + 8 + coin.sizeDelta.x / 2);
        }
    }
}
