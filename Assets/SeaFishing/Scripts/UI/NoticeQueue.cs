using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    internal enum NoticeKind { Info, Success, Warning, Funds, Purchase, Full, Sale, Discovery, Rare }

    internal sealed class NoticeQueue
    {
        private readonly Queue<(string text, NoticeKind type, FishSpecies fish, Sprite sprite)> pending = new();
        private readonly RectTransform panel;
        private readonly Text label;
        private readonly CanvasGroup group;
        private readonly Image accent, icon;
        private float time, duration;

        internal NoticeQueue(RectTransform panel, Text label)
        {
            this.panel = panel;
            this.label = label;
            group = panel.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            var background = panel.GetComponent<Image>();
            background.sprite = SpriteAssets.Load("Sprites/UI/DeckCard");
            background.type = Image.Type.Sliced;
            background.color = Color.white;
            panel.sizeDelta = new Vector2(820, 66);
            accent = FishStyle.Band(panel, "Accent", new Vector2(0,.5f), new Vector2(7,44), new Vector2(19,0));
            icon = FishStyle.Band(panel, "Catch", new Vector2(0,.5f), new Vector2(95,45), new Vector2(86,0));
            icon.preserveAspect = true;
            label.fontSize = 28;
            label.resizeTextForBestFit = true;
            label.resizeTextMaxSize = 28;
            label.resizeTextMinSize = 20;
            panel.gameObject.SetActive(false);
        }

        internal void Add(string text, NoticeKind type, FishSpecies fish = null, Sprite sprite = null)
        {
            if (type == NoticeKind.Funds || type == NoticeKind.Full || type == NoticeKind.Rare)
                foreach (var item in pending)
                    if (item.text == text) return;
            pending.Enqueue((text, type, fish, sprite));
        }

        private void Begin()
        {
            var next = pending.Dequeue();
            time = 0;
            duration = next.type == NoticeKind.Discovery ? 3.6f : 2.5f;
            accent.color = next.fish != null ? FishStyle.Of(next.fish).color : next.type switch
            {
                NoticeKind.Warning => new Color32(255, 143, 109, 255),
                NoticeKind.Funds or NoticeKind.Full => new Color32(255, 205, 98, 255),
                NoticeKind.Success or NoticeKind.Purchase or NoticeKind.Sale => new Color32(95, 220, 164, 255),
                _ => new Color32(133, 208, 244, 255)
            };
            icon.sprite = next.sprite;
            icon.enabled = next.sprite != null;
            // Reset the text rectangle before reserving space for the next price.
            CoinBalance.Set(label, "", false);
            float left = icon.enabled ? 145 : 32;
            label.rectTransform.anchoredPosition = new Vector2(left, 0);
            label.rectTransform.sizeDelta = new Vector2(820 - left - 32, 66);
            CoinBalance.Set(label, next.text, next.type == NoticeKind.Funds || next.type == NoticeKind.Sale);
        }

        internal void Tick(bool harbor, bool hidden)
        {
            if (hidden || (duration == 0 && pending.Count == 0))
            {
                if (panel.gameObject.activeSelf) panel.gameObject.SetActive(false);
                return;
            }
            if (!panel.gameObject.activeSelf) panel.gameObject.SetActive(true);
            if (duration == 0) Begin();
            panel.anchoredPosition = harbor ? new Vector2(195, -982) : new Vector2(834, -246);
            time += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(Mathf.Min(time / .16f, (duration - time) / .24f));
            if (time >= duration) duration = 0;
        }
    }
}
