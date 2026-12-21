using System;
using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    [Serializable]
    internal sealed class UpgradeOfferView
    {
        [SerializeField] private UpgradeKind kind;
        [SerializeField] private string title;
        [SerializeField] private Text details;
        [SerializeField] private Button buyButton;
        [SerializeField] private Text buyLabel;

        internal UpgradeKind Kind => kind;

        private OfferHint hint;
        private Action<int> shortage;

        internal void Bind(Action<UpgradeKind> buy, Action<int> notify)
        {
            shortage = notify;
            hint = buyButton.gameObject.AddComponent<OfferHint>();
            buyButton.onClick.AddListener(() => buy(kind));
        }

        internal void Refresh(FishingUpgrades upgrades, CastPhase phase, int balance)
        {
            UpgradeTier next = upgrades.Next(kind);
            UpgradeStatus status = upgrades.Status(kind, phase, balance);
            string value = $"{upgrades.Value(kind):0}";
            if (next != null)
                value += $" – {next.value}";

            details.text = $"{title}\nУровень {upgrades.Level(kind)}/{upgrades.MaxLevel(kind)}    {value}";
            buyButton.interactable = status == UpgradeStatus.Available;
            bool poor = status == UpgradeStatus.InsufficientFunds;
            hint.Set(poor ? $"Не хватает {next.price - balance}" : "", poor);
            hint.OnShortage = poor ? () => shortage(next.price - balance) : (Action)null;
            CoinBalance.Set(buyLabel, status switch
            {
                UpgradeStatus.MaxLevel => "Макс. уровень",
                UpgradeStatus.HabitatRequired => "Нужны новые виды",
                UpgradeStatus.CastInProgress => "После заброса",
                _ => $"Купить  {next.price}"
            }, poor || status == UpgradeStatus.Available);
        }
    }
}
