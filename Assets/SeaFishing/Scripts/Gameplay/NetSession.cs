using System;
using System.Collections.Generic;

namespace SeaFishing
{
    internal enum HarborUpgrade { Cabin, Capacity, Depth }

    internal sealed class NetSession
    {
        private readonly FishSpecies[] eligible;
        private readonly List<FishSpecies> catchList = new List<FishSpecies>();
        private readonly FishingUpgrades tackle;
        private readonly CatchLedger ledger;
        internal readonly FishingRules Rules;
        internal int Cabin { get; private set; } = 1;
        internal int CapacityLevel { get; private set; }
        internal int DepthLevel { get; private set; }
        internal int Selected { get; private set; }
        internal float Elapsed { get; private set; }
        internal bool Open => Cabin >= 2;
        internal int Capacity => Rules.netCapacity[CapacityLevel].value;
        internal int Depth => Rules.netDepth[Selected].value;
        internal IReadOnlyList<FishSpecies> Catch => catchList;
        internal bool Full => catchList.Count >= Capacity;
        internal int Value
        {
            get
            {
                int value = 0;
                foreach (var fish in catchList)
                    value += fish.price;
                return value;
            }
        }

        internal NetSession(FishingRules rules, FishingUpgrades tackle, CatchLedger ledger)
        {
            Rules = rules;
            this.tackle = tackle;
            this.ledger = ledger;
            eligible = Array.FindAll(rules.species, f => f.netAllowed);
        }

        internal event Action<FishSpecies> FishCaught;

        internal bool Tick(float seconds, Func<int, int, int> random)
        {
            if (!Open || Full || seconds <= 0)
                return false;
            int before = catchList.Count;
            Elapsed += seconds;
            while (Elapsed >= Rules.netInterval && !Full)
            {
                var fish = SpeciesPicker.Choose(eligible, Depth, random);
                catchList.Add(fish);
                FishCaught?.Invoke(fish);
                Elapsed -= Rules.netInterval;
            }
            if (Full)
                Elapsed = 0;
            return before != catchList.Count;
        }

        internal int Collect()
        {
            int count = catchList.Count;
            foreach (var fish in catchList)
                ledger.Store(fish);
            catchList.Clear();
            return count;
        }

        internal void CycleDepth() => Selected = (Selected + 1) % (DepthLevel + 1);

        internal string Offer(HarborUpgrade kind, out int price, out bool available, out int missing)
        {
            missing = 0;
            price = 0;
            available = false;
            string label;
            if (kind == HarborUpgrade.Cabin)
            {
                if (Cabin >= Rules.cabins.Length)
                    return "Хижина полностью улучшена";
                price = Rules.cabins[Cabin].price;
                label = $"Хижина  {Cabin} – {Cabin + 1}";
            }
            else
            {
                bool volume = kind == HarborUpgrade.Capacity;
                int level = volume ? CapacityLevel : DepthLevel;
                var tiers = volume ? Rules.netCapacity : Rules.netDepth;
                string name = volume ? "Места" : "Глубина";
                if (level + 1 == tiers.Length)
                    return $"{name}  {tiers[level].value}   максимум {level}/{tiers.Length - 1}";
                var next = tiers[level + 1];
                var limit = Rules.cabins[Cabin - 1];
                label = $"{tiers[level].value} – {next.value}   ур. {level}/{tiers.Length - 1}";
                price = next.price;
                if (!Open || level >= (volume ? limit.capacityLevel : limit.depthLevel))
                    return $"{label}\nНужна хижина ур. {Cabin + 1}";
                if (!volume && next.value > tackle.Value(UpgradeKind.LineLength))
                    return $"{label}\nНужна леска от {next.value}";
            }
            available = ledger.Balance >= price;
            missing = Math.Max(0, price - ledger.Balance);
            return available ? label : $"{label}   Нужно ещё {missing}";
        }

        internal bool Buy(HarborUpgrade kind)
        {
            Offer(kind, out int price, out bool available, out _);
            if (!available || !ledger.TrySpend(price))
                return false;
            if (kind == HarborUpgrade.Cabin)
                Cabin++;
            else if (kind == HarborUpgrade.Capacity)
                CapacityLevel++;
            else
                Selected = ++DepthLevel;
            return true;
        }

        internal NetData Snapshot() => new NetData
        {
            cabin = Cabin, capacity = CapacityLevel, depth = DepthLevel, selected = Selected,
            elapsed = Elapsed, fish = catchList.ConvertAll(f => f.id).ToArray()
        };

        internal void Restore(NetData data, float line)
        {
            if (data == null || data.cabin < 1 || data.cabin > Rules.cabins.Length)
                throw new System.IO.InvalidDataException("Неизвестный уровень хижины.");
            var limit = Rules.cabins[data.cabin - 1];
            if (data.capacity < 0 || data.capacity > limit.capacityLevel ||
                data.depth < 0 || data.depth > limit.depthLevel || Rules.netDepth[data.depth].value > line ||
                data.selected < 0 || data.selected > data.depth || data.fish == null ||
                data.fish.Length > Rules.netCapacity[data.capacity].value ||
                !(data.elapsed >= 0 && data.elapsed < Rules.netInterval) ||
                (data.cabin == 1 && (data.fish.Length != 0 || data.elapsed != 0)))
                throw new System.IO.InvalidDataException("Повреждены параметры сети.");
            var restored = Array.ConvertAll(data.fish, id => Array.Find(eligible, f => f.id == id));
            if (Array.Exists(restored, fish => fish == null))
                throw new System.IO.InvalidDataException("Неизвестная рыба в сети.");
            Cabin = data.cabin;
            CapacityLevel = data.capacity;
            DepthLevel = data.depth;
            Selected = data.selected;
            catchList.Clear();
            catchList.AddRange(restored);
            Elapsed = Full ? 0 : data.elapsed;
        }
    }
}
