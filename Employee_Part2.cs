using System;

namespace PartialClassExample
{
    public partial class Employee
    {
        public double CalculateNetSalary()
        {
            return BasicSalary + Allowances - Deductions;
        }

        public void DisplaySalarySlip()
        {
            Console.WriteLine("\n===== Employee Salary Slip =====");
            Console.WriteLine($"Employee ID   : {EmployeeId}");
            Console.WriteLine($"Name          : {Name}");
            Console.WriteLine($"Basic Salary  : {BasicSalary}");
            Console.WriteLine($"Allowances    : {Allowances}");
            Console.WriteLine($"Deductions    : {Deductions}");
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Net Salary    : {CalculateNetSalary()}");
        }
    }
}
