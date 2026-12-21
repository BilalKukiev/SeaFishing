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
        internal readonly NetSession Net;
        internal readonly QuestBook Quests;
        private bool readOnly;

        internal SaveService(string directory, FishingRules rules, FishingUpgrades upgrades, CatchLedger ledger)
        {
            Net = new NetSession(rules, upgrades, ledger);
            Quests = new QuestBook(Net);
            Net.FishCaught += Quests.RecordFish;
            path = Path.Combine(directory, "sea-fishing-v3.json");
            this.rules = rules;
            this.upgrades = upgrades;
            this.ledger = ledger;
        }

        internal string Load()
        {
            bool legacy = !File.Exists(path) && !File.Exists(path + ".bak");
            string source = path;
            if (legacy)
            {
                source = Path.Combine(Path.GetDirectoryName(path), "sea-fishing-v2.json");
                if (!File.Exists(source) && !File.Exists(source + ".bak"))
                    source = Path.Combine(Path.GetDirectoryName(path), "sea-fishing-v1.json");
            }
            if (!File.Exists(source) && !File.Exists(source + ".bak"))
                return null;

            foreach (string file in new[] { source, source + ".bak" })
            {
                if (!File.Exists(file))
                    continue;
                try
                {
                    var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(file));
                    if (data != null && data.version > 3)
                        break;
                    Restore(data);
                    if (legacy)
                        return file == source ? null : "Загружена резервная копия старого профиля";
                    if (file == path)
                        return null;

                    // Повреждённый файл сохраняется отдельно, чтобы не заменить исправную копию.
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
            if (data == null || (data.version < 1 || data.version > 3) || data.savedUtc <= 0 || data.balance < 0 ||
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
            float line = data.line == 0 ? rules.maximumDepth : rules.upgrades.lineLength[data.line - 1].value;
            var netData = data.version == 1 ? new NetData { cabin = 1, fish = Array.Empty<string>() } : data.net;
            if (netData == null)
                throw new InvalidDataException("Отсутствуют данные сети.");
            var totals = new Dictionary<FishSpecies, int>();
            foreach (var entry in data.collection ?? Array.Empty<SavedCatch>())
            {
                var fish = Array.Find(rules.species, f => f.id == entry?.id);
                if (fish == null || entry.count < 0 || totals.ContainsKey(fish))
                    throw new InvalidDataException("Неверные данные коллекции.");
                totals.Add(fish, entry.count);
            }
            Quests.Restore(data.version < 3 ? Array.Empty<QuestState>() : data.quests, netData, line);
            // Legacy species quests include fish still waiting in the net.
            foreach (var fish in rules.species)
            {
                counts.TryGetValue(fish, out int held);
                if (!totals.TryGetValue(fish, out int recorded))
                {
                    foreach (var quest in Quests.Rules)
                        if (quest.kind == "species" && quest.speciesId == fish.id)
                            recorded = Math.Max(recorded, Quests.State(quest).progress);
                    foreach (var pending in Net.Catch)
                        if (pending == fish) recorded--;
                }
                totals[fish] = Math.Max(held, recorded);
            }
            ledger.RestoreCollection(totals);
            ledger.Restore(data.balance, counts);
            upgrades.Restore(data.line, data.capacity, data.control);
        }

        internal bool Claim(string id)
        {
            var quest = Array.Find(Quests.Rules, q => q.id == id);
            if (readOnly || quest == null || !Quests.Ready(quest) || !ledger.CreditReward(quest.reward))
                return false;

            var state = Quests.State(quest);
            state.claimed = true;
            if (Save())
                return true;

            state.claimed = false;
            ledger.TrySpend(quest.reward);
            return false;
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
                version = 3,
                quests = Quests.Snapshot(),
                net = Net.Snapshot(),
                savedUtc = DateTime.UtcNow.Ticks,
                balance = ledger.Balance,
                line = upgrades.Level(UpgradeKind.LineLength),
                capacity = upgrades.Level(UpgradeKind.CatchCapacity),
                control = upgrades.Level(UpgradeKind.HookControl),
                collection = Array.ConvertAll(rules.species, fish =>
                    new SavedCatch { id = fish.id, count = ledger.Lifetime(fish) }),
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
