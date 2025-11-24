using System;


using AnimalExample;
using BankExample10;
using LoggerExample;
using PartialClassExample;
using ShapeExample;
using System;
using UtilityExample;
using VehicleExample;

// Aliases to avoid confusion
using BasicEmployee = Lab3_Assign.Employee;     // Corrected alias
using SalaryEmployee = PartialClassExample.Employee;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Lab3_Assign
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int choice;
            do
            {
                Console.WriteLine("\n===== Main Menu =====");
                Console.WriteLine("1. Employee Module (Basic Data)");
                Console.WriteLine("2. Bank Account Module");
                Console.WriteLine("3. MathHelper (Average Calculator)");
                Console.WriteLine("4. Logger");
                Console.WriteLine("5. Person Module");
                Console.WriteLine("6. Employee Salary Slip (Partial Class)");
                Console.WriteLine("7. Exit");
                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        BasicEmployee y = new BasicEmployee();
                        y.getData();
                        y.displayData();
                        break;

                    case 2:
                        BankAccount r = new BankAccount();
                        r.CreateAccount();
                        r.GetDeposit();
                        r.GetWithdraw();
                        r.DisplayAmt();
                        break;

                    case 3:
                        Console.Write("Enter number of elements: ");
                        int n = Convert.ToInt32(Console.ReadLine());
                        int[] values = new int[n];
                        Console.WriteLine("Enter the elements:");
                        for (int i = 0; i < n; i++)
                        {
                            Console.Write($"Element {i + 1}: ");
                            values[i] = Convert.ToInt32(Console.ReadLine());
                        }
                        double avg = MathHelper.CalculateAverage(values);
                        Console.WriteLine("The average is: " + avg);
                        break;

                    case 4:
                        Logger.LogMessage("Application started.");
                        Logger.LogMessage("Performing some task...");
                        Logger.LogMessage("Task completed successfully.");
                        Logger.LogMessage("Application ended.");
                        break;

                    case 5:
                        Person person = new Person
                        {
                            FirstName = "Kavi",
                            LastName = "Jain"
                        };
                        person.PrintFullName();
                        break;

                    case 6:
                        SalaryEmployee emp = new SalaryEmployee
                        {
                            EmployeeId = 101,
                            Name = "Kavi Jain",
                            BasicSalary = 50000,
                            Allowances = 10000,
                            Deductions = 5000
                        };
                        emp.DisplaySalarySlip();
                        break;
                    case 7:
                        Shape circle = new Circle(5);
                        Console.WriteLine("Area of Circle with radius 5: " + circle.CalculateArea());

                        // Rectangle example
                        Shape rectangle = new Rectangle(10, 6);
                        Console.WriteLine("Area of Rectangle (10 x 6): " + rectangle.CalculateArea());
                        break;
                    case 8:
                        Dog dog = new Dog("Buddy", 3, "Labrador");
                        Cat cat = new Cat("Whiskers", 2, "Gray");

                        // Display info
                        dog.DisplayInfo();
                        dog.MakeSound();
                        dog.Fetch();

                        Console.WriteLine();

                        cat.DisplayInfo();
                        cat.MakeSound();
                        cat.Scratch();
                        break;
                    case 9:
                        Car myCar = new Car
                        {
                            Brand = "Toyota",
                            Model = "Corolla"
                        };

                        myCar.StartEngine(); // inherited from Vehicle
                        myCar.Honk();        // specific to Car
                        myCar.StopEngine();  // inherited from Vehicle

                        Console.WriteLine("\nAttempting to inherit from Car will fail:");
                        Console.WriteLine("Uncommenting 'class SportsCar : Car' will give a compile-time error CS0509");
                        break;
                    case 10:
                        SavingsAccount10 myAccount10 = new SavingsAccount10
                        {
                            AccountNumber10 = "SA1001",
                            Balance10 = 50000,
                            InterestRate10 = 5
                        };

                        myAccount10.DisplayBalance10();
                        myAccount10.Deposit10(10000);
                        myAccount10.Withdraw10(2000);
                        myAccount10.CalculateInterest10();

                        Console.WriteLine("\nNote: SavingsAccount10 is sealed. No class can inherit from it.");
                        break;
                    case 11:
                        Console.WriteLine("Exiting program...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again!");
                        break;
                }

            } while (choice != 11);

                }
    }
}
