using System;

namespace BankExample10
{
    // Base class
    public class BankAccount10
    {
        public string AccountNumber10 { get; set; }
        public double Balance10 { get; set; }

        public void Deposit10(double amount)
        {
            Balance10 += amount;
            Console.WriteLine($"Deposited {amount}. New balance: {Balance10}");
        }

        public void Withdraw10(double amount)
        {
            if (amount <= Balance10)
            {
                Balance10 -= amount;
                Console.WriteLine($"Withdrew {amount}. New balance: {Balance10}");
            }
            else
            {
                Console.WriteLine("Insufficient balance!");
            }
        }

        public void DisplayBalance10()
        {
            Console.WriteLine($"Account Number: {AccountNumber10}, Balance: {Balance10}");
        }
    }
}
