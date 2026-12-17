using System;

namespace Lab3_Hunter
{
    public class TrackerHunter : Hunter
    {
        private const int BonusGold = 5;

        public override string RoleName => "Слідопит (-30% шкоди, +5 золота)";

        public TrackerHunter(string name, int initialHealth = 110, int initialGold = 50, int initialArrows = 5)
            : base(name, initialHealth, initialGold, initialArrows)
        {
        }

        protected override int CalculateGoldReward(Prey prey)
        {
            return base.CalculateGoldReward(prey) + BonusGold;
        }

        protected override int CalculateDamageTaken(Prey prey, bool isSuccess, Random random)
        {
            int baseDamage = base.CalculateDamageTaken(prey, isSuccess, random);
            return (int)Math.Round(baseDamage * 0.7);
        }
    }
}
