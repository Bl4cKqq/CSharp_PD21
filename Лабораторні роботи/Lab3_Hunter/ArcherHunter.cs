using System;

namespace Lab3_Hunter
{
    public class ArcherHunter : Hunter
    {
        private const int AccuracyBonus = 12;

        public override string RoleName => "Лучник (+12% до влучності)";

        public ArcherHunter(string name, int initialHealth = 100, int initialGold = 50, int initialArrows = 6)
            : base(name, initialHealth, initialGold, initialArrows)
        {
        }

        protected override int GetEffectiveHitChance(Prey prey)
        {
            return Math.Clamp(prey.BaseSuccessChance + AccuracyBonus, 5, 95);
        }
    }
}
