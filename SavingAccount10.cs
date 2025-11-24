using System;

namespace BankExample10
{
    // Sealed class extending BankAccount10
    public sealed class SavingsAccount10 : BankAccount10
    {
        public double InterestRate10 { get; set; } // in percentage

        public void CalculateInterest10()
        {
            double interest = Balance10 * InterestRate10 / 100;
            Console.WriteLine($"Interest at {InterestRate10}% on balance {Balance10} is {interest}");
        }
    }
}
