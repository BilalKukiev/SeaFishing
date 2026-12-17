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
                    fish.width <= 0 || fish.spawnWeight <= 0 ||
                    !(fish.minDepth >= 0 && fish.minDepth < fish.maxDepth && fish.maxDepth < float.PositiveInfinity))
                    throw new ArgumentException($"Проверьте характеристики вида {fish.id}.");
                if (fish.rarity != "common" && fish.rarity != "uncommon" &&
                    fish.rarity != "rare" && fish.rarity != "epic")
                    throw new ArgumentException($"Неизвестная редкость у {fish.id}.");
                if (string.IsNullOrWhiteSpace(fish.spritePath) || !paths.Add(fish.spritePath) ||
                    !spriteExists(fish.spritePath))
                    throw new ArgumentException($"Отсутствует или повторяется спрайт {fish.id}: {fish.spritePath}");
                total += fish.spawnWeight;
            }
            if (total > int.MaxValue)
                throw new ArgumentException("Сумма весов появления слишком велика.");
            if (!SpeciesPicker.Covers(rules.species, rules.firstFishDepth, rules.maximumDepth))
                throw new ArgumentException("Ареалы не покрывают базовую длину лески.");

            CheckTiers(rules.upgrades.lineLength, rules.maximumDepth, "lineLength");
            CheckTiers(rules.upgrades.catchCapacity, rules.capacity, "catchCapacity", rules.fishPerCast);
            CheckTiers(rules.upgrades.hookControl, rules.hookSpeed, "hookControl");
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
