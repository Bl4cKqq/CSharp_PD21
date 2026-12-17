using System;
using System.Text;
using Pr3.Task2;

namespace Pr3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Dog dog = new Dog("Buddy");
            Cat cat = new Cat("Whiskers");
            Ostrich ostrich = new Ostrich("Flightless");
            ToyDuck toyDuck = new ToyDuck();

            Animal[] animals = new Animal[] { dog, cat, ostrich };

            Console.WriteLine("=== Animals getting scared ===");
            foreach (Animal animal in animals)
            {
                animal.ToGetScared();
            }

            Console.WriteLine("\n=== ISoundeable demo ===");
            ISoundeable[] soundeables = new ISoundeable[] { dog, cat, ostrich, toyDuck };

            foreach (ISoundeable soundeable in soundeables)
            {
                soundeable.MakeSound();
                if (soundeable is Dog dogInstance)
                {
                    dogInstance.GetPaw();
                }
            }

            Console.WriteLine("\n=== ISwitcheable & Switch demo ===");
            Door door = new Door();
            Bulb bulb = new Bulb();

            Switch duckSwitch = new Switch(toyDuck);
            duckSwitch.Toggle();
            duckSwitch.Toggle();

            Switch bulbSwitch = new Switch(bulb);
            bulbSwitch.Toggle();
            bulbSwitch.Toggle();

            Switch doorSwitch = new Switch(door);
            doorSwitch.Toggle();
            doorSwitch.Toggle();

            Console.WriteLine("\n=== Type checking & casting demo ===");
            Animal animalRef = dog;
            animalRef.MakeSound();

            if (animalRef is Cat catRef)
            {
                catRef.MakeSound();
            }

            Cat? asCat = animalRef as Cat;
            if (asCat != null)
            {
                asCat.MakeSound();
            }
            else
            {
                Console.WriteLine("animalRef is not a Cat.");
            }
        }
    }
}
