using System;

namespace AnimalExample
{
    // Abstract base class
    public abstract class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }

        // Abstract method (must be implemented in derived classes)
        public abstract void MakeSound();

        // Optional: Display common info
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }
}
