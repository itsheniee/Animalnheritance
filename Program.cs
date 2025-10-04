using System;

namespace AnimalInheritance
{
    class Program
    {
        static void Main(string[] args)
        {
            Capybara capybara = new Capybara();
            capybara.name = "Shane the Capybara";
            capybara.age = 5;
            capybara.color = "Brown";
            capybara.habitat = "Wetlands";
            capybara.weight = 60.5;

            Rabbit rabbit = new Rabbit();
            rabbit.name = "Jane the Rabbit";
            rabbit.age = 4;
            rabbit.color = "White pink";
            rabbit.habitat = "Grasslands";
            rabbit.weight = 4.2;

            Fish fish = new Fish();
            fish.name = "Devi the Fish";
            fish.age = 2;
            fish.color = "silver";
            fish.habitat = "Freshwater";
            fish.weight = 0.5;

            Console.WriteLine("--- Capybara ---");
            capybara.DisplayInfo();
            capybara.Swim();

            Console.WriteLine("\n--- Rabbit ---");
            rabbit.DisplayInfo();
            rabbit.Hop();

            Console.WriteLine("\n--- Fish ---");
            fish.DisplayInfo();
            fish.LayEggs();

            Console.ReadKey();
        }
    }

    class Animal
    {
        public string name;
        public int age;
        public string color;
        public string habitat;
        public double weight;

        public void Eat()
        {
            Console.WriteLine("This animal is eating.");
        }

        public void Sleep()
        {
            Console.WriteLine("This animal is sleeping.");
        }

        public void MakeSound()
        {
            Console.WriteLine("This animal makes a sound.");
        }

        public void Move()
        {
            Console.WriteLine("This animal moves.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age} years");
            Console.WriteLine($"Color: {color}");
            Console.WriteLine($"Habitat: {habitat}");
            Console.WriteLine($"Weight: {weight} kg");
        }
    }

    class Capybara : Animal
    {
        public bool isSemiAquatic = true;

        public void Swim()
        {
            Console.WriteLine("The capybara swims gracefully in the water.");
        }
    }

    class Rabbit : Animal
    {
        public bool hasLongEars = true;

        public void Hop()
        {
            Console.WriteLine("The rabbit hops around playfully.");
        }
    }

    class Fish : Animal
    {
        public string waterType = "Freshwater";

        public void LayEggs()
        {
            Console.WriteLine("The fish lays eggs in the water.");
        }
    }
}