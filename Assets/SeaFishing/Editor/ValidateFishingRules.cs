using UnityEditor;
using UnityEngine;

namespace SeaFishing
{
    public static class ValidateFishingRules
    {
        [MenuItem("Sea Fishing/Validate Fishing Rules")]
        public static void Run()
        {
            SpeciesChecks.Run();
            var rules = FishingRulesLoader.Load();
            SpeciesChecks.CheckHabitats(rules);
            foreach (var tier in rules.upgrades.lineLength)
                if (!SpeciesPicker.Covers(rules.species, rules.firstFishDepth, tier.value))
                    Debug.Log($"Леска {tier.value} заблокирована до расширения ареалов.");
            Debug.Log($"Правила рыбалки проверены. Видов: {rules.species.Length}.");
        }
    }
}
