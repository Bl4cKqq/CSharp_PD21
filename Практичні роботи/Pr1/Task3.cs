using System;

namespace Pr1
{
    internal class Task3
    {
        public void Run()
        {
            int result;
            do
            {
                Console.Write("Enter an integer: ");
            } while (!int.TryParse(Console.ReadLine(), out result));

            Console.WriteLine($"Parsed integer: {result}");
        }
    }
}
