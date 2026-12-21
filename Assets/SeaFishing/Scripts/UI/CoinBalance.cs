using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    internal sealed class CoinBalance
    {
        private readonly Text label;
        private readonly RectTransform coin;
        private const float Gap = 12;

        internal CoinBalance(Text label, int size)
        {
            this.label = label;
            var rect = label.rectTransform;
            rect.offsetMin += new Vector2(size + Gap, 0);
            label.resizeTextForBestFit = true;
            label.resizeTextMaxSize = label.fontSize;
            label.resizeTextMinSize = 14;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.alignment = TextAnchor.MiddleCenter;

            var image = new GameObject("Coin", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.sprite = Resources.Load<Sprite>("Sprites/UI/Coin");
            image.raycastTarget = false;
            image.preserveAspect = true;
            coin = image.rectTransform;
            coin.SetParent(rect, false);
            coin.sizeDelta = new Vector2(size, size);
        }

        internal void Display(string text)
        {
            label.text = text;
            float width = Mathf.Min(label.preferredWidth, label.rectTransform.rect.width);
            coin.anchoredPosition = Vector2.left * (width / 2 + Gap + coin.sizeDelta.x / 2);
        }
    }
}
