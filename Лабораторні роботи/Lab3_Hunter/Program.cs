using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_Hunter
{
    internal class Program
    {
        private static readonly Random SharedRandom = new Random();

        private static readonly List<Prey> ForestPrey = new List<Prey>
        {
            new Prey("Заєць", baseSuccessChance: 80, goldReward: 15, minDamage: 2, maxDamage: 6),
            new Prey("Лисиця", baseSuccessChance: 65, goldReward: 25, minDamage: 5, maxDamage: 12),
            new Prey("Олень", baseSuccessChance: 55, goldReward: 35, minDamage: 8, maxDamage: 16),
            new Prey("Дикий кабан", baseSuccessChance: 40, goldReward: 50, minDamage: 15, maxDamage: 28)
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("=========================================");
                Console.WriteLine("        СИСТЕМА «МИСЛИВЕЦЬ» (ООП)        ");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Основне завдання: Один мисливець");
                Console.WriteLine("2. Додаткове завдання: Змагання мисливців");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть режим: ");

                string? mode = Console.ReadLine()?.Trim();
                switch (mode)
                {
                    case "1":
                        RunSingleHunterMode();
                        break;
                    case "2":
                        RunCompetitionMode();
                        break;
                    case "0":
                        Console.WriteLine("До побачення!");
                        return;
                    default:
                        Console.WriteLine("[Помилка] Оберіть 1, 2 або 0.\n");
                        break;
                }
            }
        }

        private static void RunSingleHunterMode()
        {
            Hunter hunter = new Hunter("Артем", initialHealth: 100, initialGold: 40, initialArrows: 5);

            Console.WriteLine("\n=== ПОЧАТКОВА ІНФОРМАЦІЯ ПРО МИСЛИВЦЯ ===");
            hunter.PrintInfo();

            while (true)
            {
                Console.WriteLine("\nДоступні дії:");
                Console.WriteLine("  1. Полювати");
                Console.WriteLine($"  2. Купити стріли ({Hunter.ArrowPrice} золота за 1 стрілу)");
                Console.WriteLine("  3. Переглянути інформацію про мисливця");
                Console.WriteLine("  0. Повернутися до головного меню");
                Console.Write("Ваш вибір: ");

                string? action = Console.ReadLine()?.Trim();
                switch (action)
                {
                    case "1":
                        Prey prey = ForestPrey[SharedRandom.Next(ForestPrey.Count)];
                        HuntResult result = hunter.Hunt(prey, SharedRandom);
                        Console.WriteLine(result.Message);
                        break;

                    case "2":
                        Console.Write("Введіть кількість стріл для купівлі: ");
                        if (int.TryParse(Console.ReadLine(), out int count))
                        {
                            hunter.BuyArrows(count);
                        }
                        else
                        {
                            Console.WriteLine("[Помилка] Введіть коректне ціле число.");
                        }
                        break;

                    case "3":
                        hunter.PrintInfo();
                        break;

                    case "0":
                        Console.WriteLine();
                        return;

                    default:
                        Console.WriteLine("[Помилка] Невідома дія. Спробуйте ще раз.");
                        break;
                }
            }
        }

        private static void RunCompetitionMode()
        {
            Hunter hunter1 = new ArcherHunter("Олександр", initialHealth: 100, initialGold: 40, initialArrows: 5);
            Hunter hunter2 = new TrackerHunter("Максим", initialHealth: 110, initialGold: 40, initialArrows: 4);

            HunterCompetition competition = new HunterCompetition(
                hunter1,
                hunter2,
                ForestPrey,
                SharedRandom,
                rounds: 4);

            competition.Run();
        }
    }
}
