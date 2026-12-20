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

        internal void Bind(Action<UpgradeKind> buy)
        {
            buyButton.onClick.AddListener(() => buy(kind));
        }

        internal void Refresh(FishingUpgrades upgrades, CastPhase phase, int balance)
        {
            UpgradeTier next = upgrades.Next(kind);
            UpgradeStatus status = upgrades.Status(kind, phase, balance);
            string value = $"{upgrades.Value(kind):0}";
            if (next != null)
                value += $" → {next.value}";

            details.text = $"{title}\nУровень {upgrades.Level(kind)}/{upgrades.MaxLevel(kind)}    {value}";
            buyButton.interactable = status == UpgradeStatus.Available;
            buyLabel.text = status switch
            {
                UpgradeStatus.MaxLevel => "Макс. уровень",
                UpgradeStatus.HabitatRequired => "Нужны новые виды",
                UpgradeStatus.CastInProgress => "После заброса",
                UpgradeStatus.InsufficientFunds => $"{next.price} монет\nНе хватает монет",
                _ => $"Купить за {next.price} монет"
            };
        }
    }
}
