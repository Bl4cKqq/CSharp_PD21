namespace Lab3_Hunter
{
    public class Prey
    {
        public string Name { get; }
        public int BaseSuccessChance { get; }
        public int GoldReward { get; }
        public int MinDamage { get; }
        public int MaxDamage { get; }

        public Prey(string name, int baseSuccessChance, int goldReward, int minDamage, int maxDamage)
        {
            Name = name;
            BaseSuccessChance = baseSuccessChance;
            GoldReward = goldReward;
            MinDamage = minDamage;
            MaxDamage = maxDamage;
        }
    }
}
