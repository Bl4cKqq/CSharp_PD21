using System;

namespace Lab3_Hunter
{
    public class Hunter
    {
        public const int ArrowPrice = 10;

        private int _health;
        private int _gold;
        private int _arrows;
        private int _preyCount;

        public string Name { get; }
        public virtual string RoleName => "Мисливець";
        public int MaxHealth { get; }
        public int Health => _health;
        public int Gold => _gold;
        public int Arrows => _arrows;
        public int PreyCount => _preyCount;
        public bool IsAlive => _health > 0;

        public Hunter(string name, int initialHealth = 100, int initialGold = 50, int initialArrows = 5)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Ім'я мисливця не може бути порожнім.", nameof(name));
            }

            if (initialHealth <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialHealth), "Початкове здоров'я має бути більшим за 0.");
            }

            if (initialGold < 0 || initialArrows < 0)
            {
                throw new ArgumentOutOfRangeException("Початкові ресурси не можуть бути від'ємними.");
            }

            Name = name.Trim();
            MaxHealth = initialHealth;
            _health = initialHealth;
            _gold = initialGold;
            _arrows = initialArrows;
            _preyCount = 0;
        }

        protected virtual int GetEffectiveHitChance(Prey prey)
        {
            return Math.Clamp(prey.BaseSuccessChance, 5, 95);
        }

        protected virtual int CalculateGoldReward(Prey prey)
        {
            return prey.GoldReward;
        }

        protected virtual int CalculateDamageTaken(Prey prey, bool isSuccess, Random random)
        {
            int rawDamage = random.Next(prey.MinDamage, prey.MaxDamage + 1);
            return isSuccess ? rawDamage / 2 : rawDamage;
        }

        public HuntResult Hunt(Prey prey, Random random)
        {
            if (!IsAlive)
            {
                return new HuntResult(
                    executed: false,
                    isSuccess: false,
                    preyName: prey.Name,
                    goldEarned: 0,
                    healthLost: 0,
                    message: $"[Відмова] {Name} виснажений (0 HP) і не може полювати!");
            }

            if (_arrows <= 0)
            {
                return new HuntResult(
                    executed: false,
                    isSuccess: false,
                    preyName: prey.Name,
                    goldEarned: 0,
                    healthLost: 0,
                    message: $"[Відмова] У мисливця {Name} немає стріл! Спочатку купіть стріли.");
            }

            _arrows--;

            int hitChance = GetEffectiveHitChance(prey);
            int roll = random.Next(1, 101);
            bool success = roll <= hitChance;

            int damage = CalculateDamageTaken(prey, success, random);
            ApplyDamage(damage);

            if (success)
            {
                int reward = CalculateGoldReward(prey);
                _gold += reward;
                _preyCount++;

                return new HuntResult(
                    executed: true,
                    isSuccess: true,
                    preyName: prey.Name,
                    goldEarned: reward,
                    healthLost: damage,
                    message: $"[Успіх] {Name} ({RoleName}) вполював «{prey.Name}»! (+1 здобич, +{reward} золота, -{damage} HP)");
            }

            return new HuntResult(
                executed: true,
                isSuccess: false,
                preyName: prey.Name,
                goldEarned: 0,
                healthLost: damage,
                message: $"[Невдача] {Name} ({RoleName}) промахнувся по «{prey.Name}» і втратив {damage} HP.");
        }

        public bool BuyArrows(int count)
        {
            if (!IsAlive)
            {
                Console.WriteLine($"[Відмова] {Name} виснажений (0 HP) і не може купувати спорядження.");
                return false;
            }

            if (count <= 0)
            {
                Console.WriteLine("[Помилка] Кількість стріл для купівлі має бути більшою за 0.");
                return false;
            }

            int totalCost = count * ArrowPrice;
            if (_gold < totalCost)
            {
                Console.WriteLine($"[Відмова] Недостатньо золота! Потрібно {totalCost} золота, а у {Name} є лише {_gold}.");
                return false;
            }

            _gold -= totalCost;
            _arrows += count;
            Console.WriteLine($"[Покупка] {Name} купив {count} стріл за {totalCost} золота. Залишок золота: {_gold}, стріл: {_arrows}.");
            return true;
        }

        private void ApplyDamage(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _health = Math.Max(0, _health - amount);
        }

        public void PrintInfo()
        {
            string status = IsAlive ? "Активний" : "Виснажений (вибув)";
            Console.WriteLine($"--- {Name} [{RoleName}] ({status}) ---");
            Console.WriteLine($"  Здоров'я: {_health}/{MaxHealth}");
            Console.WriteLine($"  Золото:   {_gold}");
            Console.WriteLine($"  Стріли:   {_arrows}");
            Console.WriteLine($"  Здобич:   {_preyCount}");
        }
    }
}
