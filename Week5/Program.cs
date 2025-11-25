using System;

namespace BankApp
{
    public class BankAccount
    {
        private string accountNumber;
        private double balance;

        public BankAccount(string accNumber, double initialBalance)
        {
            accountNumber = accNumber;

            if (initialBalance > 0)
                balance = initialBalance;
            else
                throw new ArgumentException("Initial balance must be greater than 0.");
        }

        public string AccountNumber
        {
            get { return accountNumber; }
        }

        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                    balance = value;
                else
                    throw new ArgumentException("Balance must be greater than 0.");
            }
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Successfully deposited: {amount}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Successfully withdrawn: {amount}");
            }
            else
            {
                Console.WriteLine("Withdrawal failed. Check the amount.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccount myAccount = new BankAccount("ACC12345", 1000);

            Console.WriteLine($"Account Number: {myAccount.AccountNumber}");

            myAccount.Deposit(500);

            myAccount.Withdraw(300);

            Console.WriteLine($"Remaining Balance: {myAccount.Balance}");
        }
    }
}
