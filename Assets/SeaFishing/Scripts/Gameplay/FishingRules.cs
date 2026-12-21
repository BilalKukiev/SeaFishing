using System;

namespace SeaFishing
{
    [Serializable]
    public sealed class FishingRules
    {
        public FishSpecies[] species;
        public QuestRule[] quests;
        public int netInterval;
        public UpgradeTier[] netCapacity, netDepth;
        public CabinTier[] cabins;
        public int capacity;
        public float firstFishDepth;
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
    public sealed class CabinTier
    {
        public int price, capacityLevel, depthLevel;
    }

    [Serializable]
    public sealed class FishSpecies
    {
        public string id;
        public string displayName;
        public int price;
        public string rarity;
        public int massGrams;
        public int spawnWeight;
        public int width;
        public bool netAllowed;
        public float minDepth;
        public float preferredMin, preferredMax;
        public float maxDepth;
        public string spritePath;

        public float SwimMultiplier => rarity switch
        {
            "legendary" => 1.4f,
            "epic" => 1.25f,
            "rare" => 1.15f,
            "uncommon" => 1.05f,
            _ => 1f
        };
    }
}
