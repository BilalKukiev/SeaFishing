using System;

namespace SeaFishing
{
    [Serializable]
    public sealed class FishingRules
    {
        public FishSpecies[] species;
        public int capacity;
        public float minimumDepth;
        public float maximumDepth;
        public float sinkSpeed;
        public float riseSpeed;
        public float hookSpeed;
        public UpgradeRules upgrades;
        public float powerCycleSeconds;
        public int fishPerCast;
    }

    [Serializable]
    public sealed class FishSpecies
    {
        public string id;
        public string displayName;
        public int price;
        public float minDepth;
        public float maxDepth;
        public string spritePath;
    }
}
