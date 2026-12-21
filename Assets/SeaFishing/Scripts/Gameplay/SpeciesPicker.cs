using System;

namespace SeaFishing
{
    public static class SpeciesPicker
    {
        public static int Weight(FishSpecies fish, float depth)
        {
            if (depth < fish.minDepth || depth > fish.maxDepth)
                return 0;

            float affinity = 1f;
            if (depth < fish.preferredMin)
                affinity = (depth - fish.minDepth) / (fish.preferredMin - fish.minDepth);
            else if (depth > fish.preferredMax)
                affinity = (fish.maxDepth - depth) / (fish.maxDepth - fish.preferredMax);

            int rarity = fish.rarity == "legendary" ? 1 : fish.rarity == "epic" ? 7 : fish.rarity == "rare" ? 15 :
                fish.rarity == "uncommon" ? 82 : 100;
            // Ненулевой вес на краю сохраняет покрытие в точках стыка ареалов.
            return (int)Math.Round(fish.spawnWeight * rarity * (0.08 + 0.92 * affinity));
        }

        public static FishSpecies Choose(FishSpecies[] species, float depth, Func<int, int, int> range)
        {
            int total = 0;
            foreach (var fish in species)
                total += Weight(fish, depth);

            if (total == 0)
                return null;

            int ticket = range(0, total);
            foreach (var fish in species)
            {
                int weight = Weight(fish, depth);
                if (ticket < weight)
                    return fish;
                ticket -= weight;
            }
            throw new ArgumentOutOfRangeException(nameof(range));
        }

        // Повторный проход учитывает ареалы, перечисленные в произвольном порядке.
        public static bool Covers(FishSpecies[] species, float start, float end)
        {
            float covered = start;
            while (covered < end)
            {
                float previous = covered;
                foreach (var fish in species)
                    if (fish.minDepth <= covered && fish.maxDepth > covered)
                        covered = fish.maxDepth;
                if (covered == previous)
                    return false;
            }
            return true;
        }
    }
}
