using System;
using Pr3.Task2;

namespace Pr3
{
    internal class ToyDuck : ISoundeable, ISwitcheable
    {
        public void MakeSound()
        {
            Console.WriteLine("Toy duck squeaks.");
        }

        public void TurnOn()
        {
            Console.WriteLine("Toy duck is turned on.");
        }

        public void TurnOff()
        {
            Console.WriteLine("Toy duck is turned off.");
        }
    }
}
