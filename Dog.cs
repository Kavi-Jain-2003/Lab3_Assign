using System;
using System.Xml.Linq;

namespace AnimalExample
{
    // Dog class derived from Animal
    public class Dog : Animal
    {
        public string Breed { get; set; }

        public Dog(string name, int age, string breed)
        {
            Name = name;
            Age = age;
            Breed = breed;
        }

        // Implement abstract method
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} says: Woof! Woof!");
        }

        // Unique method
        public void Fetch()
        {
            Console.WriteLine($"{Name} is fetching the ball!");
        }
    }
}
