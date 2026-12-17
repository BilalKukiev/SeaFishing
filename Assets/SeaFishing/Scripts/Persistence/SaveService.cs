using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SeaFishing
{
    internal sealed class SaveService
    {
        private readonly string path;
        private readonly FishingRules rules;
        private readonly FishingUpgrades upgrades;
        private readonly CatchLedger ledger;
        private bool readOnly;

        internal SaveService(string directory, FishingRules rules, FishingUpgrades upgrades, CatchLedger ledger)
        {
            path = Path.Combine(directory, "sea-fishing-v1.json");
            this.rules = rules;
            this.upgrades = upgrades;
            this.ledger = ledger;
        }

        internal string Load()
        {
            if (!File.Exists(path) && !File.Exists(path + ".bak"))
                return null;

            foreach (string file in new[] { path, path + ".bak" })
            {
                if (!File.Exists(file))
                    continue;
                try
                {
                    var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(file));
                    if (data != null && data.version > 1)
                        break;
                    Restore(data);
                    if (file == path)
                        return null;

                    // Preserve the rejected file and leave the valid backup intact.
                    if (File.Exists(path))
                        File.Move(path, path + ".invalid-" + DateTime.UtcNow.Ticks);
                    return "Восстановлено предыдущее сохранение";
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                                              error is ArgumentException || error is InvalidDataException)
                {
                    Debug.LogWarning($"Не удалось загрузить {file}: {error.Message}");
                }
            }
            readOnly = true;
            return "Ошибка загрузки. Автосохранение отключено";
        }

        internal void Restore(SaveData data)
        {
            if (data == null || data.version != 1 || data.savedUtc <= 0 || data.balance < 0 ||
                data.catches == null || data.catches.Length > rules.species.Length ||
                data.line < 0 || data.line > upgrades.MaxLevel(UpgradeKind.LineLength) ||
                data.capacity < 0 || data.capacity > upgrades.MaxLevel(UpgradeKind.CatchCapacity) ||
                data.control < 0 || data.control > upgrades.MaxLevel(UpgradeKind.HookControl))
                throw new InvalidDataException("Неверная версия или параметры профиля.");

            var counts = new Dictionary<FishSpecies, int>();
            long total = data.balance;
            foreach (var item in data.catches)
            {
                var species = Array.Find(rules.species, fish => fish.id == item?.id);
                if (species == null || item.count <= 0 || counts.ContainsKey(species))
                    throw new InvalidDataException("Неизвестный вид, повтор или неверное количество.");
                total += (long)item.count * species.price;
                if (total > int.MaxValue)
                    throw new InvalidDataException("Слишком большая стоимость улова.");
                counts.Add(species, item.count);
            }
            ledger.Restore(data.balance, counts);
            upgrades.Restore(data.line, data.capacity, data.control);
        }

        internal bool Save()
        {
            if (readOnly)
                return false;

            var catches = new List<SavedCatch>();
            foreach (var fish in rules.species)
                if (ledger.Count(fish) > 0)
                    catches.Add(new SavedCatch { id = fish.id, count = ledger.Count(fish) });

            var data = new SaveData
            {
                version = 1,
                savedUtc = DateTime.UtcNow.Ticks,
                balance = ledger.Balance,
                line = upgrades.Level(UpgradeKind.LineLength),
                capacity = upgrades.Level(UpgradeKind.CatchCapacity),
                control = upgrades.Level(UpgradeKind.HookControl),
                catches = catches.ToArray()
            };
            try
            {
                string temp = path + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(data, true));
                if (File.Exists(path))
                    File.Replace(temp, path, path + ".bak");
                else
                    File.Move(temp, path);
                return true;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                                          error is NotSupportedException)
            {
                Debug.LogWarning($"Ошибка записи {path}: {error.Message}");
                return false;
            }
        }
    }
}
