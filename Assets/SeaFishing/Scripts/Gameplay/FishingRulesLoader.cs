using System;
using UnityEngine;

namespace SeaFishing
{
    public static class FishingRulesLoader
    {
        public static FishingRules Load()
        {
            var asset = Resources.Load<TextAsset>("Data/FishingRules");
            if (asset == null)
                throw new ArgumentException("Не найден Resources/Data/FishingRules.json.");
            var rules = JsonUtility.FromJson<FishingRules>(asset.text);
            FishingRulesValidator.Validate(rules, path => SpriteAssets.Load(path) != null);
            return rules;
        }
    }
}
