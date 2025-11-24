using System;

namespace Lab3_Assign
{
    internal class BankAccount
    {
        internal int BankAcc;
        internal string name;
        internal float balance = 0;

        public void CreateAccount()
        {
            Console.WriteLine("Enter account number:");
            BankAcc = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter account holder name:");
            name = Console.ReadLine();
        }

        public void GetDeposit()
        {
            float deposit_amt;
            Console.WriteLine("Enter amount to deposit:");
            deposit_amt = float.Parse(Console.ReadLine());
            balance += deposit_amt; // add to balance
            Console.WriteLine("Deposit successful.");
        }

        public void GetWithdraw()
        {
            float withdraw_amt;
            Console.WriteLine("Enter amount to withdraw:");
            withdraw_amt = float.Parse(Console.ReadLine());

            if (balance >= withdraw_amt)
            {
                balance -= withdraw_amt;
                Console.WriteLine("Withdrawal successful.");
            }
            else
            {
                Console.WriteLine("Not sufficient funds to withdraw.");
            }
        }

        public void DisplayAmt()
        {
            Console.WriteLine($"Account Number: {BankAcc}");
            Console.WriteLine($"Account Holder: {name}");
            Console.WriteLine($"Your balance: {balance}");
        }
    }
}
