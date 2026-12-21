using System;

namespace SeaFishing
{
    internal static class SpeciesChecks
    {
        internal static void CheckHabitats(FishingRules rules)
        {
            if (rules.species.Length != 10)
                throw new InvalidOperationException("Ожидается десять видов.");
            foreach (var f in rules.species)
            {
                foreach (var other in rules.species)
                    if (other.SwimMultiplier < f.SwimMultiplier && other.price >= f.price)
                        throw new InvalidOperationException($"Цена не соответствует редкости {f.id}.");
                int peak = SpeciesPicker.Weight(f, f.preferredMin);
                if (peak <= 0 || SpeciesPicker.Weight(f, f.preferredMax) != peak ||
                    SpeciesPicker.Weight(f, f.minDepth - 1) != 0 || SpeciesPicker.Weight(f, f.maxDepth + 1) != 0)
                    throw new InvalidOperationException($"Неверный диапазон {f.id}.");
                int last = 0;
                for (float d = f.minDepth; d <= f.maxDepth; d += 1)
                {
                    int weight = SpeciesPicker.Weight(f, d);
                    if (weight <= 0 || weight > peak || (d <= f.preferredMin && weight < last) ||
                        (d > f.preferredMax + 1 && weight > last))
                        throw new InvalidOperationException($"Неверный вес {f.id} на глубине {d}.");
                    if (f.rarity == "legendary")
                    {
                        int total = 0;
                        foreach (var species in rules.species)
                            total += SpeciesPicker.Weight(species, d);
                        if (weight * 100L > total * 9L || f.netAllowed)
                            throw new InvalidOperationException($"Проверьте шанс легендарного улова на глубине {d}.");
                    }
                    last = weight;
                }
            }
            CheckCast(rules, "swordfish", .65, .73);
            CheckCast(rules, "oarfish", .34, .40);
        }

        // The shoal spans the entire line, so the deepest slot alone overstates encounter rates.
        private static void CheckCast(FishingRules rules, string id, double min, double max)
        {
            var fish = Array.Find(rules.species, f => f.id == id);
            if (fish == null || fish.netAllowed)
                throw new InvalidOperationException($"Проверьте доступность вида {id}.");
            var line = rules.upgrades.lineLength;
            float limit = line[line.Length - 1].value;
            double absent = 1;
            for (int i = 1; i <= rules.fishPerCast; i++)
            {
                float depth = rules.firstFishDepth + (limit - rules.firstFishDepth) * (i / (float)rules.fishPerCast);
                long total = 0;
                foreach (var other in rules.species)
                    total += SpeciesPicker.Weight(other, depth);
                if (total == 0) throw new InvalidOperationException($"Пустой ареал на глубине {depth}.");
                absent *= 1 - SpeciesPicker.Weight(fish, depth) / (double)total;
            }
            if (1 - absent < min || 1 - absent > max)
                throw new InvalidOperationException($"Шанс появления {id} за полный заброс: {1 - absent:P1}.");
        }

        internal static void Run()
        {
            var shallow = new FishSpecies { minDepth = 95, preferredMin = 95, preferredMax = 740, maxDepth = 740, spawnWeight = 60 };
            var deep = new FishSpecies { minDepth = 600, preferredMin = 600, preferredMax = 1750, maxDepth = 1750, spawnWeight = 60 };
            var fish = new[] { shallow, deep };
            CheckDistribution(fish, 600, 60, 60);
            CheckDistribution(fish, 740, 60, 60);
            deep.spawnWeight = 20;
            CheckDistribution(fish, 700, 60, 20);
            CheckDistribution(fish, 599, 60, 0);
            CheckDistribution(fish, 741, 0, 20);
            if (SpeciesPicker.Choose(fish, 1751, (min, max) => 0) != null)
                throw new InvalidOperationException("Рыба за пределами ареала.");

            Array.Reverse(fish);
            deep.minDepth = 740;
            if (!SpeciesPicker.Covers(fish, 95, 1750) || SpeciesPicker.Covers(fish, 95, 1950))
                throw new InvalidOperationException("Ошибка проверки границ ареалов.");
            deep.minDepth = 740.5f;
            if (SpeciesPicker.Covers(fish, 95, 1750))
                throw new InvalidOperationException("Пропущен разрыв между ареалами.");
        }

        private static void CheckDistribution(FishSpecies[] fish, int depth, int first, int second)
        {
            first *= 100;
            second *= 100;
            int count = 0;
            for (int i = 0; i < first + second; i++)
            {
                var chosen = SpeciesPicker.Choose(fish, depth, (min, max) =>
                {
                    if (min != 0 || max != first + second)
                        throw new InvalidOperationException("Неверная сумма весов.");
                    return i;
                });
                if (chosen == fish[0])
                    count++;
                else if (chosen != fish[1])
                    throw new InvalidOperationException("Не выбран доступный вид.");
            }
            if (count != first)
                throw new InvalidOperationException($"Неверные доли видов на глубине {depth}.");
        }
    }
}
