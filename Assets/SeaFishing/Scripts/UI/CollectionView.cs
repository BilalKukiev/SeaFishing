using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    [Serializable]
    internal sealed class CollectionView
    {
        [SerializeField] private RectTransform root, template, fill;
        [SerializeField] private Button close, sort;
        [SerializeField] private Text progress;
        private RectTransform[] cards;
        private FishSpecies[] catalog;
        private CatchLedger ledger;
        private Dictionary<FishSpecies, Sprite> sprites;
        private bool byRarity;
        internal bool Visible => root.gameObject.activeSelf;

        internal void Bind(FishSpecies[] species, CatchLedger inventory, Dictionary<FishSpecies, Sprite> icons)
        {
            catalog = (FishSpecies[])species.Clone();
            ledger = inventory;
            sprites = icons;
            Close();
            cards = new RectTransform[catalog.Length];
            for (int i = 0; i < cards.Length; i++)
            {
                var card = i == 0 ? template : UnityEngine.Object.Instantiate(template, root);
                card.anchoredPosition = template.anchoredPosition +
                    new Vector2(i % 5 * (template.rect.width + 25), -(i / 5) * (template.rect.height + 25));
                CatchRowView.CenterIcon(card.Find("Fish").GetComponent<Image>());
                cards[i] = card;
            }
            close.onClick.AddListener(Close);
            sort.onClick.AddListener(() => { byRarity = !byRarity; Refresh(); });
        }

        internal void Open()
        {
            root.gameObject.SetActive(true);
            Refresh();
        }

        internal void Close() => root.gameObject.SetActive(false);

        internal void Refresh()
        {
            if (!Visible) return;
            Array.Sort(catalog, (a, b) =>
            {
                int order = byRarity ? FishStyle.Of(a).rank.CompareTo(FishStyle.Of(b).rank) : 0;
                return order == 0 ? a.minDepth.CompareTo(b.minDepth) : order;
            });
            sort.GetComponentInChildren<Text>().text = byRarity ? "По редкости" : "По глубине";
            int known = 0;
            for (int i = 0; i < catalog.Length; i++)
            {
                var card = cards[i];
                var fish = catalog[i];
                int count = ledger.Lifetime(fish);
                bool unlocked = count > 0;
                if (unlocked) known++;
                var style = FishStyle.Of(fish);
                card.GetComponent<Image>().color = unlocked ? style.color : new Color32(52, 86, 101, 255);
                card.Find("Body").GetComponent<Image>().color = unlocked ? Color.white : new Color(.6f,.72f,.76f);
                var image = card.Find("Fish").GetComponent<Image>();
                image.sprite = sprites[fish];
                image.color = unlocked ? Color.white : new Color(.03f,.1f,.15f);
                card.Find("Lock").gameObject.SetActive(!unlocked);
                card.Find("Name").GetComponent<Text>().text = unlocked ? fish.displayName : "???";
                var rarity = card.Find("Rarity").GetComponent<Text>();
                rarity.color = style.color;
                rarity.text = unlocked ? style.title : "";
                card.Find("Details").GetComponent<Text>().text = unlocked ?
                    $"{fish.massGrams / 1000.0:0.##} кг\nГлубина {fish.minDepth}–{fish.maxDepth}\nПоймано: {count}" : "";
                var price = card.Find("Price").GetComponent<Text>();
                CoinBalance.Set(price, unlocked ? fish.price.ToString() : "", unlocked);
            }
            progress.text = $"Открыто {known} из {cards.Length} видов";
            fill.sizeDelta = new Vector2(((RectTransform)fill.parent).rect.width * known / cards.Length, fill.sizeDelta.y);
        }
    }
}
