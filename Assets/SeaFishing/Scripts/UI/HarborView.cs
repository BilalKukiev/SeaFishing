using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    [Serializable]
    internal sealed class HarborView
    {
        [SerializeField] private GameObject[] manual;
        [SerializeField] private Image background, artwork, preview;
        [SerializeField] private Sprite sunset, water, netSprite;
        [SerializeField] private Sprite[] cabins;
        [SerializeField] private Image[] slots;
        [SerializeField] private Text heading, caption, stats, timer, counter, wallet;
        [SerializeField] private Button primary, capacity, depth, cycle, switchView, back;
        private NetSession net;
        private CatchLedger ledger;
        private Action<int> shortage;
        private Dictionary<FishSpecies, Sprite> sprites;
        private bool cabin;
        private int lastSecond = -1;

        internal bool Visible => background.gameObject.activeSelf;

        internal void Bind(NetSession session, CatchLedger inventory, Dictionary<FishSpecies, Sprite> icons,
            Action<string, FishingCue?> commit, Action<int> notify)
        {
            net = session;
            ledger = inventory;
            shortage = notify;
            foreach (var button in new[] { primary, capacity, depth })
                button.gameObject.AddComponent<OfferHint>();
            sprites = icons;
            foreach (var slot in slots)
            {
                CatchRowView.CenterIcon(slot);
                slot.rectTransform.sizeDelta -= new Vector2(12, 12);
            }
            primary.onClick.AddListener(() =>
            {
                if (cabin)
                {
                    if (net.Buy(HarborUpgrade.Cabin))
                        commit($"Хижина улучшена до уровня {net.Cabin}", FishingCue.Purchase);
                }
                else
                {
                    int count = net.Collect();
                    if (count > 0)
                        commit($"В садок перенесено: {count}", FishingCue.Net);
                }
            });
            capacity.onClick.AddListener(() =>
            {
                if (net.Buy(HarborUpgrade.Capacity))
                    commit("Вместимость увеличена", FishingCue.Purchase);
            });
            depth.onClick.AddListener(() =>
            {
                if (net.Buy(HarborUpgrade.Depth))
                    commit("Новая глубина открыта", FishingCue.Purchase);
            });
            cycle.onClick.AddListener(() =>
            {
                net.CycleDepth();
                commit($"Глубина сети: {net.Depth}", null);
            });
            back.onClick.AddListener(Close);
            switchView.onClick.AddListener(() => Open(!cabin));
            Close();
            Refresh();
        }

        internal void Close()
        {
            background.gameObject.SetActive(false);
            foreach (var panel in manual)
                panel.SetActive(true);
        }

        internal void Open(bool showCabin)
        {
            cabin = showCabin || !net.Open;
            foreach (var panel in manual)
                panel.SetActive(false);
            background.gameObject.SetActive(true);
            Refresh();
        }

        private static void Label(Button button, string label, bool enabled)
        {
            CoinBalance.Set(button.GetComponentInChildren<Text>(true), label, false);
            button.interactable = enabled;
        }

        private void Offer(Button button, HarborUpgrade kind)
        {
            string details = net.Offer(kind, out int price, out bool enabled, out int missing);
            string title = kind == HarborUpgrade.Capacity ? "Вместимость" :
                kind == HarborUpgrade.Depth ? "Глубина" : "Улучшить хижину";
            var hint = button.GetComponent<OfferHint>();
            hint.Set(details, missing > 0);
            hint.OnShortage = missing > 0 ? () => shortage(missing) : (Action)null;
            var text = button.GetComponentInChildren<Text>(true);
            text.fontSize = 30;
            CoinBalance.Set(text, price > 0 ? $"{title}   {price}" :
                kind == HarborUpgrade.Cabin ? "Хижина улучшена" : title + " макс.", price > 0);
            button.interactable = enabled;
        }

        internal void Refresh()
        {
            counter.text = net.Open ? $"Сеть  {net.Catch.Count}/{net.Capacity}" : "Сеть закрыта";
            if (!Visible)
                return;

            CoinBalance.Set(wallet, $"Баланс  {ledger.Balance}");
            background.sprite = cabin ? sunset : water;
            artwork.sprite = cabin ? cabins[net.Cabin - 1] : netSprite;
            capacity.gameObject.SetActive(!cabin);
            depth.gameObject.SetActive(!cabin);
            cycle.gameObject.SetActive(!cabin);
            timer.gameObject.SetActive(!cabin);
            preview.gameObject.SetActive(cabin && net.Cabin < cabins.Length);
            Label(switchView, cabin ? "Ловля сетью" : "К хижине", net.Open);
            for (int i = 0; i < slots.Length; i++)
            {
                bool filled = !cabin && i < net.Catch.Count;
                slots[i].gameObject.SetActive(filled);
                if (filled)
                {
                    var fish = net.Catch[i];
                    slots[i].sprite = sprites[fish];
                    FishStyle.Band(slots[i].rectTransform, "Rarity", new Vector2(.5f,0),
                        new Vector2(62, 6), new Vector2(0, -2)).color = FishStyle.Of(fish).color;
                }
            }

            if (cabin)
            {
                heading.text = $"Хижина рыбака    {net.Cabin}/{cabins.Length}";
                CoinBalance.Set(caption, net.Open ? "Сеть работает и во время ручной ловли" : "Для сети нужна хижина уровня 2", false);
                Offer(primary, HarborUpgrade.Cabin);
                if (net.Cabin < cabins.Length)
                {
                    preview.sprite = cabins[net.Cabin];
                    var next = net.Rules.cabins[net.Cabin];
                    stats.text = $"Уровень {net.Cabin + 1} откроет " + (net.Open ? "улучшения" : "сеть") +
                        $"\nВместимость до {net.Rules.netCapacity[next.capacityLevel].value}" +
                        $", глубина до {net.Rules.netDepth[next.depthLevel].value}";
                }
                else
                    stats.text = "Открыты все уровни сети";
                return;
            }

            heading.text = $"Ловля сетью    {net.Catch.Count}/{net.Capacity}";
            CoinBalance.Set(caption, $"Глубина {net.Depth}      Улов на {net.Value}");
            var hint = primary.GetComponent<OfferHint>();
            hint.OnShortage = null;
            hint.Set("", false);
            stats.text = $"Одна рыба за {net.Rules.netInterval} с\nПосле сбора продай улов в садке";
            Offer(capacity, HarborUpgrade.Capacity);
            Offer(depth, HarborUpgrade.Depth);
            Label(cycle, "Сменить глубину", net.DepthLevel > 0);
            Label(primary, "Собрать улов", net.Catch.Count > 0);
            lastSecond = -1;
            RefreshTimer();
        }

        internal void RefreshTimer()
        {
            if (!Visible || cabin)
                return;
            int left = Mathf.CeilToInt(net.Rules.netInterval - net.Elapsed);
            if (left == lastSecond)
                return;
            lastSecond = left;
            timer.text = net.Full ? "Сеть заполнена" : $"Следующая рыба через {left} с";
        }
    }
}
