using System;

namespace SeaFishing
{
    internal static class SpeciesChecks
    {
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
