using System;
using System.Collections.Generic;

namespace Lab3_Hunter
{
    public class HunterCompetition
    {
        private readonly Hunter _firstHunter;
        private readonly Hunter _secondHunter;
        private readonly IReadOnlyList<Prey> _availablePrey;
        private readonly Random _random;
        private readonly int _rounds;

        public HunterCompetition(
            Hunter firstHunter,
            Hunter secondHunter,
            IReadOnlyList<Prey> availablePrey,
            Random random,
            int rounds = 4)
        {
            _firstHunter = firstHunter;
            _secondHunter = secondHunter;
            _availablePrey = availablePrey;
            _random = random;
            _rounds = rounds;
        }

        public void Run()
        {
            Console.WriteLine("\n=======================================================");
            Console.WriteLine("               ЗМАГАННЯ МИСЛИВЦІВ                      ");
            Console.WriteLine("=======================================================");
            Console.WriteLine("Учасники змагання:");
            _firstHunter.PrintInfo();
            Console.WriteLine();
            _secondHunter.PrintInfo();

            for (int round = 1; round <= _rounds; round++)
            {
                if (!_firstHunter.IsAlive && !_secondHunter.IsAlive)
                {
                    Console.WriteLine("\nОбидва мисливці виснажені. Змагання завершено достроково.");
                    break;
                }

                Console.WriteLine($"\n==================== РАУНД {round} / {_rounds} ====================");
                ExecuteTurn(_firstHunter);
                ExecuteTurn(_secondHunter);
            }

            PrintFinalResults();
        }

        private void ExecuteTurn(Hunter hunter)
        {
            Console.WriteLine($"\n>>> Хід мисливця: {hunter.Name} <<<");
            if (!hunter.IsAlive)
            {
                Console.WriteLine($"{hunter.Name} вибув через відсутність здоров'я і пропускає хід.");
                return;
            }

            bool turnFinished = false;
            while (!turnFinished)
            {
                Console.WriteLine($"Стан: HP={hunter.Health}/{hunter.MaxHealth}, Золото={hunter.Gold}, Стріли={hunter.Arrows}, Здобич={hunter.PreyCount}");
                Console.WriteLine("  1. Полювати");
                Console.WriteLine($"  2. Купити стріли ({Hunter.ArrowPrice} золота за 1 стрілу)");
                Console.WriteLine("  3. Переглянути повну інформацію");
                Console.WriteLine("  4. Завершити хід");
                Console.Write("Оберіть дію: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        Prey prey = _availablePrey[_random.Next(_availablePrey.Count)];
                        HuntResult result = hunter.Hunt(prey, _random);
                        Console.WriteLine(result.Message);
                        if (result.Executed)
                        {
                            turnFinished = true;
                        }
                        break;

                    case "2":
                        Console.Write("Скільки стріл купити? ");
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

                    case "4":
                        Console.WriteLine($"{hunter.Name} пропускає решту ходу.");
                        turnFinished = true;
                        break;

                    default:
                        Console.WriteLine("[Помилка] Невідома команда. Спробуйте ще раз.");
                        break;
                }
            }
        }

        private void PrintFinalResults()
        {
            Console.WriteLine("\n=======================================================");
            Console.WriteLine("              ПІДСУМКИ ЗМАГАННЯ МИСЛИВЦІВ              ");
            Console.WriteLine("=======================================================");
            _firstHunter.PrintInfo();
            Console.WriteLine();
            _secondHunter.PrintInfo();
            Console.WriteLine("-------------------------------------------------------");

            Console.WriteLine($"Порівняння здобичі: {_firstHunter.Name} ({_firstHunter.PreyCount}) vs {_secondHunter.Name} ({_secondHunter.PreyCount})");

            if (_firstHunter.PreyCount > _secondHunter.PreyCount)
            {
                Console.WriteLine($"ПЕРЕМОЖЕЦЬ: {_firstHunter.Name}!");
            }
            else if (_secondHunter.PreyCount > _firstHunter.PreyCount)
            {
                Console.WriteLine($"ПЕРЕМОЖЕЦЬ: {_secondHunter.Name}!");
            }
            else
            {
                Console.WriteLine("РЕЗУЛЬТАТ: Нічия! Обидва мисливці отримали однакову кількість здобичі.");
            }
            Console.WriteLine("=======================================================\n");
        }
    }
}
