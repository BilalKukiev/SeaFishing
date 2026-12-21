using System.Collections.Generic;

namespace SeaFishing
{
    public sealed class CatchLedger
    {
        private readonly Dictionary<FishSpecies, int> quantities = new();
        private readonly Dictionary<FishSpecies, int> lifetime = new();
        internal event System.Action<FishSpecies, bool> Stored;
        internal int Lifetime(FishSpecies fish) => lifetime.TryGetValue(fish, out var n) ? n : 0;

        internal void RestoreCollection(Dictionary<FishSpecies, int> totals)
        {
            lifetime.Clear();
            foreach (var pair in totals)
                lifetime[pair.Key] = pair.Value;
        }

        public int Quantity { get; private set; }
        public int Value { get; private set; }
        public int Balance { get; private set; }
        public int Count(FishSpecies species) => quantities.TryGetValue(species, out int count) ? count : 0;

        public void Store(FishSpecies species)
        {
            quantities[species] = Count(species) + 1;
            Quantity++;
            Value += species.price;
            int previous = Lifetime(species);
            lifetime[species] = previous == int.MaxValue ? previous : previous + 1;
            Stored?.Invoke(species, previous == 0);
        }

        internal void Restore(int balance, Dictionary<FishSpecies, int> counts)
        {
            quantities.Clear();
            Balance = balance;
            Quantity = Value = 0;
            foreach (var pair in counts)
            {
                quantities.Add(pair.Key, pair.Value);
                Quantity += pair.Value;
                Value += pair.Key.price * pair.Value;
            }
        }

        internal bool CreditReward(int reward)
        {
            if (reward <= 0 || (long)Balance + Value + reward > int.MaxValue)
                return false;
            Balance += reward;
            return true;
        }

        public bool TrySpend(int price)
        {
            if (price <= 0 || Balance < price)
                return false;

            Balance -= price;
            return true;
        }

        public int Sell()
        {
            int proceeds = Value;
            Balance += proceeds;
            quantities.Clear();
            Quantity = Value = 0;
            return proceeds;
        }
    }
}
