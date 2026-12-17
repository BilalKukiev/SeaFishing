using System;
using System.Collections.Generic;

namespace SeaFishing
{
    internal enum UpgradeKind { LineLength, CatchCapacity, HookControl }
    internal enum UpgradeStatus { Available, InsufficientFunds, CastInProgress, HabitatRequired, MaxLevel }

    [Serializable]
    public sealed class UpgradeRules
    {
        public UpgradeTier[] lineLength;
        public UpgradeTier[] catchCapacity;
        public UpgradeTier[] hookControl;
    }

    [Serializable]
    public sealed class UpgradeTier
    {
        public int value;
        public int price;
    }

    internal sealed class FishingUpgrades
    {
        private const int DefaultHookSpeed = 1150;
        private readonly FishingRules rules;
        private readonly Dictionary<UpgradeKind, int> levels = new();

        internal FishingUpgrades(FishingRules rules)
        {
            this.rules = rules;
        }

        private UpgradeTier[] Tiers(UpgradeKind kind) => kind switch
        {
            UpgradeKind.LineLength => rules.upgrades?.lineLength,
            UpgradeKind.CatchCapacity => rules.upgrades?.catchCapacity,
            UpgradeKind.HookControl => rules.upgrades?.hookControl,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        internal void Restore(int line, int capacity, int control)
        {
            levels[UpgradeKind.LineLength] = line;
            levels[UpgradeKind.CatchCapacity] = capacity;
            levels[UpgradeKind.HookControl] = control;
        }

        internal int Level(UpgradeKind kind) => levels.TryGetValue(kind, out int level) ? level : 0;
        internal int MaxLevel(UpgradeKind kind) => Tiers(kind)?.Length ?? 0;

        internal float Value(UpgradeKind kind)
        {
            int level = Level(kind);
            if (level > 0)
                return Tiers(kind)[level - 1].value;

            return kind switch
            {
                UpgradeKind.LineLength => rules.maximumDepth,
                UpgradeKind.CatchCapacity => rules.capacity,
                UpgradeKind.HookControl => rules.hookSpeed > 0 ? rules.hookSpeed : DefaultHookSpeed,
                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            };
        }

        internal UpgradeTier Next(UpgradeKind kind)
        {
            int level = Level(kind);
            return level < MaxLevel(kind) ? Tiers(kind)[level] : null;
        }

        internal UpgradeStatus Status(UpgradeKind kind, CastPhase phase, int balance)
        {
            UpgradeTier next = Next(kind);
            if (next == null)
                return UpgradeStatus.MaxLevel;
            if (kind == UpgradeKind.LineLength &&
                !SpeciesPicker.Covers(rules.species, rules.firstFishDepth, next.value))
                return UpgradeStatus.HabitatRequired;
            if (phase != CastPhase.Ready)
                return UpgradeStatus.CastInProgress;

            return balance < next.price ? UpgradeStatus.InsufficientFunds : UpgradeStatus.Available;
        }

        internal bool TryPurchase(UpgradeKind kind, CastPhase phase, CatchLedger ledger)
        {
            if (Status(kind, phase, ledger.Balance) != UpgradeStatus.Available ||
                !ledger.TrySpend(Next(kind).price))
                return false;

            levels[kind] = Level(kind) + 1;
            return true;
        }
    }
}
