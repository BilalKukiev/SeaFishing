using System;
using System.Collections.Generic;

namespace SeaFishing
{
    public static class FishingRulesValidator
    {
        public static void Validate(FishingRules rules, Func<string, bool> spriteExists)
        {
            if (rules?.species == null || rules.species.Length == 0 || rules.upgrades == null)
                throw new ArgumentException("Не заданы виды рыб или улучшения.");
            if (!(rules.firstFishDepth > 0 && rules.firstFishDepth < rules.minimumDepth &&
                  rules.minimumDepth <= rules.maximumDepth && rules.maximumDepth < float.PositiveInfinity &&
                  rules.capacity > 0 && rules.capacity <= rules.fishPerCast &&
                  rules.sinkSpeed > 0 && rules.riseSpeed > 0 && rules.hookSpeed > 0 && rules.powerCycleSeconds > 0))
                throw new ArgumentException("Проверьте глубины, вместимость, скорости и время заброса.");

            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            long total = 0;
            foreach (var fish in rules.species)
            {
                if (fish == null || string.IsNullOrWhiteSpace(fish.id) || !ids.Add(fish.id))
                    throw new ArgumentException($"Пустой или повторяющийся id вида «{fish?.id}».");
                if (string.IsNullOrWhiteSpace(fish.displayName) || fish.price <= 0 || fish.massGrams <= 0 ||
                    fish.width <= 0 || fish.width >= 137 || fish.spawnWeight <= 0 ||
                    !(fish.minDepth >= 0 && fish.minDepth < fish.maxDepth &&
                      fish.minDepth <= fish.preferredMin && fish.preferredMin <= fish.preferredMax &&
                      fish.preferredMax <= fish.maxDepth && fish.maxDepth < float.PositiveInfinity))
                    throw new ArgumentException($"Проверьте характеристики вида {fish.id}.");
                if (fish.rarity != "common" && fish.rarity != "uncommon" &&
                    fish.rarity != "rare" && fish.rarity != "epic" && fish.rarity != "legendary")
                    throw new ArgumentException($"Неизвестная редкость у {fish.id}.");
                if (string.IsNullOrWhiteSpace(fish.spritePath) || !paths.Add(fish.spritePath) ||
                    !spriteExists(fish.spritePath))
                    throw new ArgumentException($"Отсутствует или повторяется спрайт {fish.id}: {fish.spritePath}");
                total += (long)fish.spawnWeight * 100;
            }
            if (total > int.MaxValue)
                throw new ArgumentException("Сумма весов появления слишком велика.");
            if (!SpeciesPicker.Covers(rules.species, rules.firstFishDepth, rules.maximumDepth))
                throw new ArgumentException("Ареалы не покрывают базовую длину лески.");

            CheckTiers(rules.upgrades.lineLength, rules.maximumDepth, "lineLength");
            CheckTiers(rules.upgrades.catchCapacity, rules.capacity, "catchCapacity", rules.fishPerCast);
            CheckTiers(rules.upgrades.hookControl, rules.hookSpeed, "hookControl");
            if (rules.netInterval <= 0 || rules.netCapacity == null || rules.netDepth == null ||
                rules.netCapacity.Length == 0 || rules.netDepth.Length == 0 || rules.cabins?.Length != 5)
                throw new ArgumentException("Проверьте настройки сети и хижины.");
            QuestBook.Validate(rules);
            foreach (var tiers in new[] { rules.netCapacity, rules.netDepth })
            {
                if (tiers[0] == null || tiers[0].price != 0 || tiers[0].value <= 0)
                    throw new ArgumentException("Неверная начальная характеристика сети.");
                CheckTiers(new List<UpgradeTier>(tiers).GetRange(1, tiers.Length - 1).ToArray(),
                    tiers[0].value, "net");
            }
            if (rules.netCapacity[rules.netCapacity.Length - 1].value > 31 ||
                rules.netDepth[0].value > rules.maximumDepth ||
                rules.upgrades.lineLength.Length == 0 ||
                rules.netDepth[rules.netDepth.Length - 1].value > rules.upgrades.lineLength[rules.upgrades.lineLength.Length - 1].value ||
                rules.cabins[4] == null || rules.cabins[4].capacityLevel != rules.netCapacity.Length - 1 ||
                rules.cabins[4].depthLevel != rules.netDepth.Length - 1)
                throw new ArgumentException("Проверьте пределы сети.");
            foreach (var tier in rules.netDepth)
                if (!Array.Exists(rules.species, f => f.netAllowed && f.minDepth <= tier.value && tier.value <= f.maxDepth))
                    throw new ArgumentException($"Нет рыбы для сети на глубине {tier.value}.");
            for (int i = 0; i < rules.cabins.Length; i++)
            {
                var c = rules.cabins[i];
                var prev = i == 0 ? null : rules.cabins[i - 1];
                if (c == null || c.capacityLevel >= rules.netCapacity.Length || c.depthLevel >= rules.netDepth.Length ||
                    (i == 0 ? c.price != 0 || c.capacityLevel != 0 || c.depthLevel != 0 :
                     c.price <= prev.price || c.capacityLevel < prev.capacityLevel || c.depthLevel < prev.depthLevel))
                    throw new ArgumentException($"Неверные параметры хижины {i + 1}.");
            }
        }

        private static void CheckTiers(UpgradeTier[] tiers, float value, string name, int limit = int.MaxValue)
        {
            if (tiers == null)
                throw new ArgumentException($"Нет таблицы {name}.");
            int price = 0;
            foreach (var tier in tiers)
            {
                if (tier == null || tier.price <= price || tier.value <= value || tier.value > limit)
                    throw new ArgumentException($"Проверьте цену и значение в {name} после {value}.");
                price = tier.price;
                value = tier.value;
            }
        }
    }
}
