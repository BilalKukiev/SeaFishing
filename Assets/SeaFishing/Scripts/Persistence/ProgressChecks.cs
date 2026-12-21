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
                Debug.Log("Проверены квесты, снасти, сеть, хижина, перенос профиля и восстановление копии.");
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
                Require(upgrades.MaxLevel(kind) == 20);
                for (int i = 0; i < upgrades.MaxLevel(kind); i++)
                {
                    int price = upgrades.Next(kind).price;
                    Require(upgrades.Status(kind, CastPhase.Ready, price - 1) == UpgradeStatus.InsufficientFunds);
                    Require(upgrades.Status(kind, CastPhase.Ready, price) == UpgradeStatus.Available);
                    Require(upgrades.TryPurchase(kind, CastPhase.Ready, ledger));
                }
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
            foreach (var fish in rules.species)
                Require(restored.Lifetime(fish) == 1);
            foreach (UpgradeKind kind in Enum.GetValues(typeof(UpgradeKind)))
                Require(levels.Level(kind) == levels.MaxLevel(kind));

            File.WriteAllText(Path.Combine(directory, "sea-fishing-v3.json"), "{}");
            Require(reader.Load() != null && restored.Balance == 0 && restored.Value == value);
            foreach (var fish in rules.species)
                Require(restored.Count(fish) == 1);
            Require(reader.Save() && reader.Load() == null);

            var net = reader.Net;
            Require(!net.Tick(90, (a, b) => a) && !net.Buy(HarborUpgrade.Capacity));
            restored.Sell();
            Require(net.Buy(HarborUpgrade.Cabin));
            Require(!net.Tick(29, (a, b) => a) && net.Tick(1, (a, b) => a));
            Require(net.Tick(90, (a, b) => a) && net.Full && !net.Tick(90, (a, b) => a));
            Require(reader.Save());
            int balance = restored.Balance;
            Require(net.Collect() == 4 && net.Collect() == 0 && restored.Balance == balance);
            Require(reader.Load() == null && net.Full && restored.Quantity == 0);
            var pending = net.Catch[0];
            Require(restored.Lifetime(pending) == 1);
            Require(net.Collect() == 4 && restored.Quantity == 4);
            Require(restored.Lifetime(pending) == 5);
            Require(reader.Save() && reader.Load() == null && restored.Lifetime(pending) == 5);
            Require(net.Buy(HarborUpgrade.Capacity) && !net.Buy(HarborUpgrade.Capacity));
            Require(net.Buy(HarborUpgrade.Depth) && net.Depth == 1750);
            net.CycleDepth();
            Require(net.Depth == 700 && !net.Tick(12, (a, b) => a));
            Require(reader.Save() && reader.Load() == null && net.Elapsed == 12 && net.Capacity == 6);

            string migration = Directory.CreateDirectory(Path.Combine(directory, "migration")).FullName;
            string oldPath = Path.Combine(migration, "sea-fishing-v1.json");
            var old = new SaveData
            {
                version = 1, savedUtc = 1, balance = 1000000, capacity = 1, control = 2,
                catches = new[] { new SavedCatch { id = rules.species[0].id, count = 3 } }
            };
            string original = UnityEngine.JsonUtility.ToJson(old, true);
            File.WriteAllText(oldPath, original);
            var migrated = new SaveService(migration, rules, levels, restored);
            Require(migrated.Load() == null && restored.Quantity == 3 && restored.Balance == old.balance);
            Require(restored.Lifetime(rules.species[0]) == 3);
            Require(levels.Level(UpgradeKind.CatchCapacity) == 1 && levels.Level(UpgradeKind.HookControl) == 2);
            net = migrated.Net;
            Require(net.Cabin == 1 && net.Buy(HarborUpgrade.Cabin));
            Require(!net.Buy(HarborUpgrade.Depth));
            for (int i = 0; i < rules.upgrades.lineLength.Length; i++)
                Require(levels.TryPurchase(UpgradeKind.LineLength, CastPhase.Ready, restored));
            for (int i = 2; i < rules.cabins.Length; i++)
                Require(net.Buy(HarborUpgrade.Cabin));
            foreach (var kind in new[] { HarborUpgrade.Capacity, HarborUpgrade.Depth })
            {
                var tiers = kind == HarborUpgrade.Capacity ? rules.netCapacity : rules.netDepth;
                Require(tiers.Length == 21);
                var empty = new System.Collections.Generic.Dictionary<FishSpecies, int>();
                for (int i = 1; i < tiers.Length; i++)
                {
                    int price = tiers[i].price;
                    restored.Restore(price - 1, empty);
                    Require(!net.Buy(kind) && restored.Balance == price - 1);
                    restored.Restore(price, empty);
                    Require(net.Buy(kind) && restored.Balance == 0);
                }
            }
            foreach (HarborUpgrade kind in Enum.GetValues(typeof(HarborUpgrade)))
                Require(!net.Buy(kind));
            Require(net.Tick(999, (a, b) => b - 1) && net.Full && net.Elapsed == 0);
            Require(migrated.Save() && File.ReadAllText(oldPath) == original);
            Require(migrated.Load() == null && net.Cabin == 5 && net.Catch.Count == 31 && net.Depth == 5800);
            foreach (var fish in net.Catch)
                Require(fish.netAllowed && fish.minDepth <= net.Depth && fish.maxDepth >= net.Depth);
            CheckQuests(directory, rules);
            CheckLegacyCollection(directory, rules);
        }

        private static void CheckLegacyCollection(string directory, FishingRules rules)
        {
            var ledger = new CatchLedger();
            var service = new SaveService(directory, rules, new FishingUpgrades(rules), ledger);
            var fish = rules.species[0];
            var quest = Array.Find(rules.quests, q => q.speciesId == fish.id);
            var legacy = new SaveData
            {
                version = 3, savedUtc = 1, catches = Array.Empty<SavedCatch>(),
                net = new NetData { cabin = 2, fish = new[] { fish.id } },
                quests = new[] { new QuestState { id = quest.id, progress = 1 } }
            };
            service.Restore(legacy);
            Require(ledger.Lifetime(fish) == 0);
            legacy.quests[0].progress = 4;
            service.Restore(legacy);
            Require(ledger.Lifetime(fish) == 3);
            int discoveries = 0;
            ledger.Stored += (_, first) => { if (first) discoveries++; };
            Require(service.Net.Collect() == 1 && ledger.Lifetime(fish) == 4);
            ledger.Store(rules.species[1]);
            ledger.Store(rules.species[1]);
            Require(discoveries == 1 && ledger.Lifetime(rules.species[1]) == 2);
        }

        private static void CheckQuests(string directory, FishingRules rules)
        {
            string folder = Directory.CreateDirectory(Path.Combine(directory, "quests")).FullName;
            var ledger = new CatchLedger();
            var saves = new SaveService(folder, rules, new FishingUpgrades(rules), ledger);
            var book = saves.Quests;
            var first = Array.Find(book.Rules, q => q.id == "cabin1-rod");
            var second = Array.Find(book.Rules, q => q.id == "cabin2-rod");
            var sale = Array.Find(book.Rules, q => q.id == "cabin1-sale");
            var best = Array.Find(book.Rules, q => q.id == "cabin1-cast");
            var fish = rules.species[0];
            var side = Array.Find(book.Rules, q => q.speciesId == fish.id);

            var old = new SaveData
            {
                version = 2, savedUtc = 1, balance = 1000, catches = Array.Empty<SavedCatch>(),
                net = saves.Net.Snapshot()
            };
            string source = Path.Combine(folder, "sea-fishing-v2.json");
            string json = UnityEngine.JsonUtility.ToJson(old, true);
            File.WriteAllText(source, json);
            Require(saves.Load() == null && ledger.Balance == 1000);
            Require(!saves.Claim(first.id) && !saves.Claim(second.id));
            book.RecordCast(2);
            book.RecordCast(1);
            Require(book.State(best).progress == 2);
            book.RecordCast(3);
            Require(book.Ready(first) && book.Ready(best) && book.State(second).progress == 0);
            for (int i = 0; i < side.target - 1; i++)
                book.RecordFish(fish);
            book.RecordSale(150);
            Require(saves.Claim(first.id) && ledger.Balance == 1000 + first.reward);
            Require(!saves.Claim(first.id) && book.State(sale).progress == 150);
            Require(saves.Load() == null && !saves.Claim(first.id) && ledger.Balance == 1000 + first.reward);
            Require(File.ReadAllText(source) == json);
            Require(saves.Net.Buy(HarborUpgrade.Cabin) && book.Ready(best));
            book.RecordSale(150);
            Require(book.Ready(sale) && book.State(second).progress == 0);
            book.RecordCast(2);
            Require(book.State(second).progress == 2 && !book.Ready(side));
            Require(saves.Net.Tick(30, (a, b) => a) && book.Ready(side));
            var later = Array.Find(book.Rules, q => q.speciesId == fish.id && q.id != side.id);
            int before = book.State(later).progress;
            Require(saves.Net.Collect() == 1 && book.State(later).progress == before);
            Require(saves.Claim(side.id) && saves.Load() == null && !saves.Claim(side.id));
            Require(book.State(second).progress == 2 && book.Ready(best));

            // Каталог вместо временного файла имитирует отказ записи в тестовом профиле.
            string temp = Path.Combine(folder, "sea-fishing-v3.json.tmp");
            Directory.CreateDirectory(temp);
            int balance = ledger.Balance;
            Require(!saves.Claim(best.id) && ledger.Balance == balance && book.Ready(best));
            Directory.Delete(temp);
            Require(saves.Claim(best.id) && ledger.Balance == balance + best.reward);

            old.balance = 100000;
            old.net = new NetData { cabin = rules.cabins.Length, fish = Array.Empty<string>() };
            saves.Restore(old);
            for (int i = 0; i < 10; i++)
                book.RecordCast(15);
            book.RecordSale(30000);
            foreach (var species in rules.species)
                for (int i = 0; i < 50; i++)
                    book.RecordFish(species);
            int expected = old.balance;
            foreach (var quest in book.Rules)
            {
                Require(saves.Claim(quest.id));
                expected += quest.reward;
            }
            Require(saves.Load() == null && ledger.Balance == expected);
            foreach (var quest in book.Rules)
                Require(book.State(quest).claimed && !saves.Claim(quest.id));
        }

        private static void Require(bool condition)
        {
            if (!condition)
                throw new InvalidOperationException("Ошибка проверки прогресса рыбалки.");
        }
    }
}
#endif
