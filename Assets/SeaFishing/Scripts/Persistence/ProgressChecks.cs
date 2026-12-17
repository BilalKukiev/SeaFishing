#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SeaFishing
{
    internal static class ProgressChecks
    {
        [MenuItem("Sea Fishing/Check Progress")]
        private static void Check()
        {
            string directory = Path.Combine(Application.temporaryCachePath, "FishingCheck-" + Guid.NewGuid());
            Directory.CreateDirectory(directory);
            try
            {
                Run(directory, FishingRulesLoader.Load());
                Debug.Log("Проверены покупки, продажа, сохранение и восстановление резервной копии.");
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        internal static void Run(string directory, FishingRules rules)
        {
            var ledger = new CatchLedger();
            var upgrades = new FishingUpgrades(rules);
            var saves = new SaveService(directory, rules, upgrades, ledger);
            int funds = 0;
            foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind)))
            {
                var table = kind == UpgradeKind.LineLength ? rules.upgrades.lineLength :
                    kind == UpgradeKind.CatchCapacity ? rules.upgrades.catchCapacity : rules.upgrades.hookControl;
                foreach (var tier in table)
                    funds += tier.price;
            }
            saves.Restore(new SaveData
            {
                version = 1, savedUtc = 1, balance = funds, catches = Array.Empty<SavedCatch>()
            });
            foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind)))
            {
                Require(!upgrades.TryPurchase(kind, CastPhase.Rise, ledger));
                for (int i = 0; i < upgrades.MaxLevel(kind); i++)
                    Require(upgrades.TryPurchase(kind, CastPhase.Ready, ledger));
                Require(!upgrades.TryPurchase(kind, CastPhase.Ready, ledger));
            }
            Require(ledger.Balance == 0);
            foreach (var fish in rules.species)
                ledger.Store(fish);
            int value = ledger.Value;
            Require(saves.Save());
            Require(ledger.Sell() == value && ledger.Sell() == 0 && saves.Save());
            var restored = new CatchLedger();
            var levels = new FishingUpgrades(rules);
            var reader = new SaveService(directory, rules, levels, restored);
            Require(reader.Load() == null && restored.Balance == value && restored.Quantity == 0);
            foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind)))
                Require(levels.Level(kind) == levels.MaxLevel(kind));

            File.WriteAllText(Path.Combine(directory, "sea-fishing-v1.json"), "{}");
            Require(reader.Load() != null && restored.Balance == 0 && restored.Value == value);
            foreach (var fish in rules.species)
                Require(restored.Count(fish) == 1);
            Require(reader.Save() && reader.Load() == null);
        }

        private static void Require(bool condition)
        {
            if (!condition)
                throw new InvalidOperationException("Ошибка проверки прогресса рыбалки.");
        }
    }
}
#endif
