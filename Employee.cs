using System;

namespace Lab3_Assign
{
    internal class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public float Salary { get; set; }

        public void getData()
        {
            Console.Write("Enter name: ");
            Name = Console.ReadLine();

            Console.Write("Enter age: ");
            Age = int.Parse(Console.ReadLine());

            Console.Write("Enter salary: ");
            Salary = float.Parse(Console.ReadLine());
        }

        public void displayData()
        {
            Console.WriteLine("\n===== Employee Details =====");
            Console.WriteLine($"Name   : {Name}");
            Console.WriteLine($"Age    : {Age}");
            Console.WriteLine($"Salary : {Salary}");
        }
    }
}
