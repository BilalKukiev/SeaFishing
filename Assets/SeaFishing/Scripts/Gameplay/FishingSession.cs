using System;
using System.Collections.Generic;
using UnityEngine;

namespace SeaFishing
{
    public enum CastPhase { Ready, Aim, Sink, Rise }

    public sealed class FishingSession
    {
        public const float LaneWidth = 550;
        public const float HookRadius = 19;

        public sealed class Fish
        {
            public FishSpecies Species;
            public float X;
            public float Depth;
            public float Speed;
            public bool Caught;
        }

        public readonly List<Fish> Shoal = new List<Fish>();
        public CastPhase Phase { get; private set; }
        public float Power { get; private set; }
        public float Depth { get; private set; }
        public float TargetDepth { get; private set; }
        public float HookX { get; private set; } = LaneWidth / 2;
        public int Caught { get; private set; }
        public event Action<int> CastFinished;

        public int Capacity => (int)Upgrades.Value(UpgradeKind.CatchCapacity);
        internal FishingUpgrades Upgrades { get; }

        private readonly FishingRules rules;
        private float aimTime;

        public FishingSession(FishingRules rules)
        {
            this.rules = rules;
            Upgrades = new FishingUpgrades(rules);
        }

        public void Press()
        {
            if (Phase == CastPhase.Ready)
            {
                Phase = CastPhase.Aim;
                aimTime = 0;
                Power = 0;
                return;
            }

            if (Phase != CastPhase.Aim)
                return;

            TargetDepth = Mathf.Lerp(rules.minimumDepth, Upgrades.Value(UpgradeKind.LineLength), Power);
            Caught = 0;
            Depth = 0;
            HookX = LaneWidth / 2;
            Shoal.Clear();
            for (int index = 0; index < rules.fishPerCast; index++)
            {
                float fraction = (index + 1f) / rules.fishPerCast;
                float depth = Mathf.Lerp(95, TargetDepth, fraction);
                FishSpecies species = ChooseSpecies(depth);
                if (species == null)
                    continue;
                Shoal.Add(new Fish
                {
                    X = index % 4 == 0 ? LaneWidth / 2 : UnityEngine.Random.Range(45f, LaneWidth - 45),
                    Depth = depth,
                    Species = species,
                    Speed = UnityEngine.Random.Range(40f, 100f) * (index % 2 == 0 ? 1 : -1)
                });
            }
            Phase = CastPhase.Sink;
        }

        private FishSpecies ChooseSpecies(float depth)
        {
            FishSpecies selected = null;
            int eligible = 0;
            foreach (FishSpecies species in rules.species)
            {
                if (depth < species.minDepth || depth > species.maxDepth)
                    continue;
                eligible++;
                if (UnityEngine.Random.Range(0, eligible) == 0)
                    selected = species;
            }
            return selected;
        }

        public void Step(float dt, float? pointerX)
        {
            if (Phase == CastPhase.Aim)
            {
                aimTime += dt;
                Power = Mathf.PingPong(aimTime * 2 / rules.powerCycleSeconds, 1);
                return;
            }

            if (Phase != CastPhase.Sink && Phase != CastPhase.Rise)
                return;

            foreach (Fish fish in Shoal)
            {
                fish.X += fish.Speed * dt;
                if (fish.X <= 40 || fish.X >= LaneWidth - 40)
                {
                    fish.X = Mathf.Clamp(fish.X, 40, LaneWidth - 40);
                    fish.Speed = -fish.Speed;
                }
            }

            if (Phase == CastPhase.Sink)
            {
                Depth = Mathf.MoveTowards(Depth, TargetDepth, rules.sinkSpeed * dt);
                if (Depth >= TargetDepth)
                    Phase = CastPhase.Rise;
                return;
            }

            float previousDepth = Depth;
            float previousX = HookX;
            if (pointerX.HasValue)
            {
                float targetX = Mathf.Clamp(pointerX.Value, 24, LaneWidth - 24);
                HookX = Mathf.MoveTowards(HookX, targetX, Upgrades.Value(UpgradeKind.HookControl) * dt);
            }
            Depth = Mathf.MoveTowards(Depth, 0, rules.riseSpeed * dt);

            int capacity = Capacity;
            foreach (Fish fish in Shoal)
            {
                if (fish.Caught || fish.Depth < Depth - HookRadius || fish.Depth > previousDepth + HookRadius)
                    continue;

                float pointOnPath = Mathf.InverseLerp(previousDepth, Depth, fish.Depth);
                if (Mathf.Abs(fish.X - Mathf.Lerp(previousX, HookX, pointOnPath)) > 42)
                    continue;

                fish.Caught = true;
                Caught++;
                if (Caught >= capacity)
                    break;
            }

            if (Depth <= 0 || Caught >= capacity)
            {
                Phase = CastPhase.Ready;
                CastFinished?.Invoke(Caught);
            }
        }
    }

}
