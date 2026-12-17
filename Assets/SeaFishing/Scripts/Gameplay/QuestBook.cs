using System;
using System.Collections.Generic;
using System.IO;

namespace SeaFishing
{
    [Serializable]
    public sealed class QuestRule
    {
        public string id, kind, speciesId;
        public int cabin, target, reward;
    }

    [Serializable]
    internal sealed class QuestState
    {
        public string id;
        public int progress;
        public bool claimed;
    }

    internal sealed class QuestBook
    {
        private readonly NetSession net;
        private readonly Dictionary<string, QuestState> states = new Dictionary<string, QuestState>();
        internal QuestRule[] Rules => net.Rules.quests;
        internal int Cabin => net.Cabin;

        internal QuestBook(NetSession net)
        {
            this.net = net;
            Restore(Array.Empty<QuestState>(), 1);
        }

        internal static void Validate(FishingRules rules)
        {
            var ids = new HashSet<string>();
            if (rules.quests == null || rules.quests.Length == 0)
                throw new ArgumentException("Отсутствуют квесты.");
            foreach (var q in rules.quests)
            {
                if (q == null || string.IsNullOrWhiteSpace(q.id) || !ids.Add(q.id) ||
                    q.reward <= 0 || q.target <= 0 || q.cabin < 0 || q.cabin > rules.cabins.Length)
                    throw new ArgumentException($"Проверьте параметры квеста {q?.id}.");
                if (q.kind == "species")
                {
                    if (q.cabin != 0 || !Array.Exists(rules.species, f => f.id == q.speciesId))
                        throw new ArgumentException($"Проверьте вид для квеста {q.id}.");
                }
                else if (q.cabin == 0 || (q.kind != "rod" && q.kind != "sale" && q.kind != "cast") ||
                    (q.kind == "cast" && q.target > rules.upgrades.catchCapacity[rules.upgrades.catchCapacity.Length - 1].value))
                    throw new ArgumentException($"Недоступная цель квеста {q.id}.");
            }
        }

        internal QuestState State(QuestRule q) => states[q.id];
        internal bool Ready(QuestRule q) => q.cabin <= Cabin && !State(q).claimed && State(q).progress >= q.target;

        internal void RecordFish(FishSpecies fish) => Advance("species", 1, fish.id);
        internal void RecordSale(int coins) => Advance("sale", coins);

        internal void RecordCast(int count)
        {
            Advance("rod", count);
            Advance("cast", count);
        }

        private void Advance(string kind, int amount, string species = null)
        {
            if (amount <= 0)
                return;
            foreach (var q in Rules)
            {
                if (q.kind != kind || q.cabin > Cabin || (kind == "species" && q.speciesId != species))
                    continue;
                var state = State(q);
                if (state.claimed)
                    continue;
                state.progress = kind == "cast" ? Math.Min(q.target, Math.Max(state.progress, amount))
                    : state.progress + Math.Min(amount, q.target - state.progress);
            }
        }

        internal QuestState[] Snapshot() => Array.ConvertAll(Rules, q => new QuestState
        {
            id = q.id, progress = State(q).progress, claimed = State(q).claimed
        });

        internal void Restore(QuestState[] saved, int cabin)
        {
            if (saved == null)
                throw new InvalidDataException("Отсутствует прогресс квестов.");
            var loaded = new Dictionary<string, QuestState>();
            foreach (var item in saved)
            {
                var q = Array.Find(Rules, rule => rule.id == item?.id);
                if (q == null || loaded.ContainsKey(q.id) || item.progress < 0 ||
                    (q.cabin > cabin && (item.claimed || item.progress > 0)))
                    throw new InvalidDataException("Повреждены данные квестов.");
                loaded.Add(q.id, new QuestState
                {
                    id = q.id, claimed = item.claimed,
                    progress = item.claimed ? q.target : Math.Min(q.target, item.progress)
                });
            }
            states.Clear();
            foreach (var q in Rules)
                states.Add(q.id, loaded.TryGetValue(q.id, out var value) ? value : new QuestState { id = q.id });
        }
    }
}
