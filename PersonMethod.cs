using System;

namespace PartialClassExample
{
    // Second part of Person class containing methods
    public partial class Person
    {
        public void PrintFullName()
        {
            Console.WriteLine($"Full Name: {FirstName} {LastName}");
        }
    }
}
