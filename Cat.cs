using System;

namespace AnimalExample
{
    public class Cat : Animal
    {
        public string Color { get; set; }

        public Cat(string name, int age, string color)
        {
            Name = name;
            Age = age;
            Color = color;
        }

        // Implement abstract method
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} says: Meow! Meow!");
        }

        // Unique method
        public void Scratch()
        {
            Console.WriteLine($"{Name} is scratching the furniture!");
        }
    }
}
