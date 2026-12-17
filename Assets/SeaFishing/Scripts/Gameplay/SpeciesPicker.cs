using System;

namespace SeaFishing
{
    public static class SpeciesPicker
    {
        public static FishSpecies Choose(FishSpecies[] species, float depth, Func<int, int, int> range)
        {
            int total = 0;
            foreach (var fish in species)
                if (fish.minDepth <= depth && depth <= fish.maxDepth)
                    total += fish.spawnWeight;

            if (total == 0)
                return null;

            int ticket = range(0, total);
            foreach (var fish in species)
            {
                if (depth < fish.minDepth || depth > fish.maxDepth)
                    continue;
                if (ticket < fish.spawnWeight)
                    return fish;
                ticket -= fish.spawnWeight;
            }
            throw new ArgumentOutOfRangeException(nameof(range));
        }

        // Extend the connected interval even when the catalog is out of depth order.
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
